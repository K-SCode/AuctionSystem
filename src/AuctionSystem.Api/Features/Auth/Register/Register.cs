using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Infrastructure;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auth;

public static class Register
{
    public static async Task<RegisterResponse> Handle(
        RegisterRequest request,
        AppDbContext dbContext,
        IPasswordHasher<User> passwordHasher,
        CancellationToken ct)
    {
        var email = request.Email.ToLowerInvariant();
        if (await dbContext.Users.AnyAsync(u => u.Email == email,ct))
        {
            throw new InvalidOperationException("Email is already registered");
        }
        
        var passwordHash = passwordHasher.HashPassword(null!, request.Password);
        
        var user = new User(email, passwordHash);
        
        dbContext.Users.Add(user);
        dbContext.Wallets.Add(new Wallet(user.Id));

        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            throw new DbUpdateException("An error occured while registering user", ex);
        }
        
        return new RegisterResponse(user.Id, user.Email);
    }
}