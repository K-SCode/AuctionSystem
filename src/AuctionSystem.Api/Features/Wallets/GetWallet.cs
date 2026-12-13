using System.Security.Claims;
using AuctionSystem.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Wallets;

public static class GetWallet
{
    public static async Task<WalletResponse> Handle(
        ClaimsPrincipal user,
        AppDbContext dbContext,
        CancellationToken ct)
    {
        var userId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        
        var wallet = await dbContext.Wallets.FirstOrDefaultAsync(w => w.UserId == userId,ct);

        var reservations = await dbContext.WalletReservations.
            Where(r => r.UserId == userId)
            .Select(r => 
                new ReservationItem(r.Id,
                    r.UserId,
                    r.AuctionId,
                    r.Auction.Title,
                    r.Status,
                    r.Amount))
            .ToListAsync(ct);
        
        return wallet == null
            ? throw new InvalidOperationException("Wallet not found")
            : new WalletResponse(wallet.Available,wallet.Reserved,reservations);
    }
}