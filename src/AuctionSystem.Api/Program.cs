using System.Text;
using System.Threading.RateLimiting;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features;
using AuctionSystem.Api.Features.Auctions;
using AuctionSystem.Api.Features.Auth;
using AuctionSystem.Api.Features.Bids.Service;
using AuctionSystem.Api.Features.Bids.Service.Strategy;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.RealTime;
using AuctionSystem.Api.Workers;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Npgsql;
using Scalar.AspNetCore;
using Polly;
using Polly.Retry;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuctionReader,AuctionReader>();
builder.Services.AddHostedService<OutBoxWorker>();
builder.Services.AddHostedService<AuctionCloserWorker>();

var strategy = builder.Configuration.GetValue<string>("Bidding:Strategy");
switch (strategy)
{
    case "Unsafe":
        builder.Services.AddScoped<IBidService, UnsafeBidService>();
        break;
    case "Pessimistic":
        builder.Services.AddKeyedScoped<IBidService, PessimisticBidService>("retry-bid");
        builder.Services.AddScoped<IBidService,RetryingBidService>();
        break;
    case "Optimistic":
        builder.Services.AddKeyedScoped<IBidService, OptimisticBidService>("retry-bid");
        builder.Services.AddScoped<IBidService,RetryingBidService>();
        break;
    default:
        throw new InvalidOperationException($"Unknown strategy: {strategy}");
}
builder.Services.AddExceptionHandler<DatabaseExeptionHanlder>();

builder.Services.AddRateLimiter(limiterOptions =>
{
    limiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    limiterOptions.AddPolicy("IpRateLimiter", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1),
                PermitLimit = 200,
                SegmentsPerWindow = 6,
                AutoReplenishment = true
            }));
});

builder.Services.AddResiliencePipeline("bid-db", pipeline =>
{
    pipeline.AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromMilliseconds(50),
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        ShouldHandle = new PredicateBuilder().Handle<Exception>(exception =>
        {
            if (exception is DbUpdateConcurrencyException)
                return true;
            var postgres = exception as PostgresException ?? exception.InnerException as PostgresException;
            return postgres?.SqlState is PostgresErrorCodes.LockNotAvailable
                or PostgresErrorCodes.DeadlockDetected;
        })
    });
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration.GetSection("Jwt:Issuer").Value,
            ValidateAudience = true,
            ValidAudience = builder.Configuration.GetSection("Jwt:Audience").Value,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(
                    builder.Configuration.GetSection("Jwt:Key").Value!))
        };
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];
                if (!string.IsNullOrEmpty(token)
                    && context.Request.Path.StartsWithSegments("/hubs"))
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

var signalR = builder.Services.AddSignalR();

var redis = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redis))
    signalR.AddStackExchangeRedis(redis);

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    app.MapScalarApiReference();

}
app.UseHttpsRedirection();

app.UseRateLimiter();

var api = app.MapGroup("/api")
    .RequireRateLimiting("IpRateLimiter");

api.MapGroup("/auth")
    .MapAuthEndpoints();

api.MapGroup("/auctions")
    .MapAuctionEndpoints();

api.MapGroup("/wallets")
    .MapWalletEndpoints();

app.MapHub<AuctionHub>("/hubs/auction")
    .RequireAuthorization();

app.Run();


