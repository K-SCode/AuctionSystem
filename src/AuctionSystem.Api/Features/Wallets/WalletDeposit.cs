using System.Security.Claims;
using AuctionSystem.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Wallets;

public static class WalletDeposit
{
    public static async Task Handle(
        WalletDepositRequest request,
        ClaimsPrincipal user,
        AppDbContext dbContext,
        CancellationToken ct
    )
    {
        var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var wallet = await dbContext.Wallets.FirstOrDefaultAsync(
            w => w.UserId == userId, ct);

        if (wallet is null)
            throw new InvalidOperationException("Wallet not found");
        
        wallet.Deposit(request.Amount);
        
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException("An error occurred", e);
        }
    }
}

public record WalletDepositRequest(
    decimal Amount);