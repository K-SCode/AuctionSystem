using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Extensions;
using FluentResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auth.Login;

public static class Login
{
    public static async Task<IResult> Handle(
        LoginRequest request,
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        ITokenProvider tokenProvider,
        CancellationToken ct)
    {
        var email = request.Email.ToLowerInvariant();
        if (!await dbContext.Users.AnyAsync(u => u.Email == email,ct))
        {
            return Result.Fail(new InvalidCredentialsError()).ToProblem();
        }
        var user = await dbContext.Users.SingleAsync(u => u.Email == email, ct);
        if (passwordHasher.VerifyHashedPassword(user,
                user.PasswordHash,
                request.Password) == PasswordVerificationResult.Failed)
        {
            return Result.Fail(new InvalidCredentialsError()).ToProblem();
        }

        var token = tokenProvider.Create(user);
        return TypedResults.Ok(new LoginResponse(token));
    }
}