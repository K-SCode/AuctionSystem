using System.Text;
using System.Threading.RateLimiting;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features.Auctions;
using AuctionSystem.Api.Features.Auctions.Create;
using AuctionSystem.Api.Features.Auctions.Get;
using AuctionSystem.Api.Features.Auctions.List;
using AuctionSystem.Api.Features.Auth;
using AuctionSystem.Api.Features.Auth.Login;
using AuctionSystem.Api.Features.Auth.Register;
using AuctionSystem.Api.Features.Bids;
using AuctionSystem.Api.Features.Wallets;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Filters;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();

builder.Services.AddDbContext<AppDbContext>();
builder.Services.AddScoped<ITokenProvider, TokenProvider>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

builder.Services.AddRateLimiter(limiterOptions =>
{
    limiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    limiterOptions.AddPolicy("IpRateLimiter", httpContext =>
        RateLimitPartition.GetSlidingWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new SlidingWindowRateLimiterOptions
            {
                Window = TimeSpan.FromMinutes(1),
                PermitLimit = 100,
                SegmentsPerWindow = 6,
                AutoReplenishment = true
            }));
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
    });
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();

builder.Services.AddValidatorsFromAssemblyContaining<Program>();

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

    app.MapOpenApi();
    app.MapScalarApiReference();

}
app.UseHttpsRedirection();

app.UseRateLimiter();

var api = app.MapGroup("/api")
    .RequireRateLimiting("IpRateLimiter");

var auth = api.MapGroup("/auth").WithTags("Auth");
auth.MapPost("/register", Register.Handle)
    .AllowAnonymous()
    .Produces<RegisterResponse>(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status409Conflict)
    .AddEndpointFilter<ValidationFilter<RegisterRequest>>();

auth.MapPost("/login", Login.Handle)
    .AllowAnonymous()
    .Produces<LoginResponse>()
    .ProducesProblem(StatusCodes.Status401Unauthorized)
    .AddEndpointFilter<ValidationFilter<LoginRequest>>();

var auction = api.MapGroup("/auctions").WithTags("Auction");
auction.MapGet("/", ListAuctions.Handle);
auction.MapGet("/{AuctionId:guid}", GetAuction.Handle)
    .Produces<GetAuctionResponse>()
    .ProducesProblem(StatusCodes.Status404NotFound)
    .AddEndpointFilter<ValidationFilter<GetAuctionRequest>>();
auction.MapPost("/", CreateAuction.Handle)
    .RequireAuthorization()
    .Produces<Guid>(StatusCodes.Status201Created)
    .AddEndpointFilter<ValidationFilter<CreateAuctionRequest>>();
auction.MapPost("/{AuctionId:guid}/bids", PlaceBid.Handle)
    .RequireAuthorization()
    .Produces(StatusCodes.Status201Created)
    .ProducesProblem(StatusCodes.Status404NotFound)
    .ProducesProblem(StatusCodes.Status409Conflict)
    .ProducesProblem(StatusCodes.Status410Gone)
    .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
    .AddEndpointFilter<ValidationFilter<BidRequest>>();

var wallet = api.MapGroup("/wallets").WithTags("Wallet");
wallet.MapGet("/", GetWallet.Handle)
    .RequireAuthorization()
    .Produces<WalletResponse>();
wallet.MapPost("/deposit", WalletDeposit.Handle)
    .RequireAuthorization()
    .AddEndpointFilter<ValidationFilter<WalletDepositRequest>>();
app.Run();
