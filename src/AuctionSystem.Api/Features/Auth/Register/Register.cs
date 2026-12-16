using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Extensions;
using FluentResults;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auth.Register;

public static class Register
{
    public static async Task<IResult> Handle(
        RegisterRequest request,
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        CancellationToken ct)
    {
        var email = request.Email.ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(u => u.Email == email,ct))
        {
            return Result.Fail(new EmailTokenError()).ToProblem();
        }
        
        var passwordHash = passwordHasher.HashPassword(null!, request.Password);
        
        var user = new User(email, passwordHash);
        
        dbContext.Users.Add(user);
        dbContext.Wallets.Add(new Wallet(user.Id));

        await dbContext.SaveChangesAsync(ct);
        
        return TypedResults.Json(
            new RegisterResponse(user.Id, user.Email),
            statusCode: StatusCodes.Status201Created);
    }
}