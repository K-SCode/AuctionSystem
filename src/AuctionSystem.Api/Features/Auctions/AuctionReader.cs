using AuctionSystem.Api.Features.Auctions.Get;
using AuctionSystem.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auctions;

public class AuctionReader(AppDbContext context) : IAuctionReader
{
    public Task<GetAuctionResponse?> GetAuctionAsync(Guid auctionId, CancellationToken ct)
    {
        var query = context.Auctions.AsNoTracking()
            .Where(a => a.Id == auctionId).Select(a => new GetAuctionResponse(
                a.Id,
                a.Title,
                a.Description,
                a.StartPrice,
                a.MinIncrement,
                a.CurrentPrice,
                a.BidCount,
                a.Status,
                a.StartsAt,
                a.EndsAt,
                a.ClosedAt,
                context.Bids
                    .Where(b => b.AuctionId == a.Id)
                    .OrderByDescending(b => b.PlacedAt)
                    .Take(10)
                    .Select(b => new BidItem(b.Amount, b.PlacedAt))
                    .ToList()))
            .FirstOrDefaultAsync(ct);

        return query;
    }
}