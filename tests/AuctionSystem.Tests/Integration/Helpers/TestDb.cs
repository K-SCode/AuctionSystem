using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AuctionSystem.Tests.Integration.Helpers;

public class TestDb(IServiceProvider services)
{
    public async Task<AuctionSnapshot> SnapshotAsync(Guid auctionId)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        var auction = await db.Auctions.AsNoTracking()
            .SingleOrDefaultAsync(a => a.Id == auctionId);
        var bids = await db.Bids.AsNoTracking()
            .Where(b => b.AuctionId == auctionId)
            .OrderBy(b => b.PlacedAt)
            .Select(b => new BidRow(b.Amount, b.PlacedAt))
            .ToListAsync();

        var activeReservations = await db.WalletReservations.AsNoTracking()
            .Where(r => r.AuctionId == auctionId && r.Status == ReservationStatus.Active)
            .Select(r => new ReservationRow(r.UserId, r.Amount))
            .ToListAsync();

        var wallets = await db.Wallets.AsNoTracking()
            .Select(w => new WalletRow(w.UserId, w.Available, w.Reserved))
            .ToListAsync();
        
        return new AuctionSnapshot(auction!.CurrentPrice, auction.EndsAt,auction.Status, bids.Count, bids, activeReservations, wallets);
    }
}
public record BidRow(decimal Amount, DateTimeOffset PlacedAt);

public record ReservationRow(Guid UserId, decimal Amount);

public record WalletRow(Guid UserId, decimal Avaiable, decimal Reserved);

public record AuctionSnapshot(
    decimal CurrentPrice,
    DateTimeOffset EndsAt,
    AuctionStatus Status,
    int BidCount,
    List<BidRow> Bids,
    List<ReservationRow> Reservations,
    List<WalletRow> Wallets);