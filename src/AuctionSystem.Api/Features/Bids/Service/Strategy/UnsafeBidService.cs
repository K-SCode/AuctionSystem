using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Bids.Service.Strategy;

public class UnsafeBidService(AppDbContext context,TimeProvider timeProvider) : IBidService
{
    public async Task<Result<Auction>> PlaceAsync(
        Guid userId,
        Guid auctionId,
        decimal amount,
        Guid idempotencyKey,
        CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow();
        var wallet = await context.Wallets.SingleOrDefaultAsync(
            w => w.UserId == userId,ct);
        if(wallet == null)
            throw new DataInconsistencyException("User don't have a wallet");
         
        var auction =  await context.Auctions.SingleOrDefaultAsync(
            a => a.Id == auctionId,ct);
        if(auction == null)
            return Result.Fail(new AuctionNotFoundError(auctionId));
        
        var check = auction.EnsureCanAcceptBid(userId, amount,now);
        if (check.IsFailed)
            return check;
        var reserve = wallet.Reserve(auction.Id, amount);
        if(reserve.IsFailed)
            return reserve;
        
        if (auction.HighestBidderId is not null)
        {
            var previousWallet = await context.Wallets.Include(w =>
                                         w.Reservations.Where(
                                             r => r.AuctionId == auction.Id
                                                                && r.Status == ReservationStatus.Active))
                                     .SingleOrDefaultAsync(w => w.UserId == auction.HighestBidderId, ct)
                                 ?? throw new DataInconsistencyException("Previous bid leader has no wallet");

            previousWallet.Release(auction.Id);
        }
        
        context.Bids.Add(new Bid(
            userId,
            auction.Id,
            amount,
            DateTimeOffset.UtcNow,
            idempotencyKey));
        
        auction.AcceptBid(userId, amount,now);

        await context.SaveChangesAsync(ct);

        return Result.Ok(auction);
    }
}