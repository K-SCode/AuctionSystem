using System.Security.Claims;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Wallets;

public static class GetWallet
{
    public static async Task<IResult> Handle(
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

        if (wallet is null)
            throw new DataInconsistencyException("User wallet not found");
        
        return TypedResults.Ok(new WalletResponse(wallet.Available,wallet.Reserved,reservations));
    }
}