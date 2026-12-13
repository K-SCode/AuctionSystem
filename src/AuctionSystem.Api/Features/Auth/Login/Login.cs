using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auth;

public static class Login
{
    public static async Task<LoginResponse> Handle(
        LoginRequest request,
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        ITokenProvider tokenProvider,
        CancellationToken ct)
    {
        var email = request.Email.ToLowerInvariant();
        if (!await dbContext.Users.AnyAsync(u => u.Email == email,ct))
        {
            throw new InvalidOperationException("Email does not exist");
        }
        var user = await dbContext.Users.SingleAsync(u => u.Email == email, ct);
        if (passwordHasher.VerifyHashedPassword(user,
                user.PasswordHash,
                request.Password) ==
            PasswordVerificationResult.Failed)
        {
            return new LoginResponse(null!);
        }

        return new LoginResponse(tokenProvider.Create(user));
    }
}