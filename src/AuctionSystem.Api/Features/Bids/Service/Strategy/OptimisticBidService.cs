using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Features.Bids.Helper;
using AuctionSystem.Api.Infrastructure;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Bids.Service.Strategy;

public class OptimisticBidService(AppDbContext context, TimeProvider timeProvider) : IBidService
{
    public async Task<Result<Auction>> PlaceAsync(Guid userId, Guid auctionId, decimal amount, Guid idempotencyKey, CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow();
        var auction = await context.Auctions.SingleOrDefaultAsync(a => a.Id == auctionId,ct);
        if(auction == null)
            return Result.Fail(new AuctionNotFoundError(auctionId));

        var check = auction.EnsureCanAcceptBid(userId, amount, now);
        if (check.IsFailed)
            return check;
        
        var userWallet = await context.Wallets.FirstOrDefaultAsync(
                 w => w.UserId == userId,ct) 
             ?? throw new DataInconsistencyException("User don't have a wallet");
        
        var reserve = userWallet.Reserve(auction.Id, amount);
        if(reserve.IsFailed)
            return reserve;

        if (auction.HighestBidderId is not null)
        {
            var previousBidderWallet = await context.Wallets.Include(w =>
                        w.Reservations.Where(
                            r => r.AuctionId == auction.Id
                                 && r.Status == ReservationStatus.Active))
                    .SingleOrDefaultAsync(w => w.UserId == auction.HighestBidderId, ct)
                ?? throw new DataInconsistencyException("Previous bid leader has no wallet");
            
            previousBidderWallet.Release(auction.Id);
        }
        context.Bids.Add(new Bid(
            userId,
            auction.Id,
            amount,
            DateTimeOffset.UtcNow,
            idempotencyKey));
        
        var previousBidderId = auction.HighestBidderId;
        var endsAtBefore = auction.EndsAt;
        auction.AcceptBid(userId, amount,now);
        
        BidEventHelper.CreateBidPlaceMessage(context, userId, amount, auction,now);

        if (previousBidderId is not null)
        {
            BidEventHelper.CreateOutBidMessage(context, amount, auction, previousBidderId,now);
        }
        if(endsAtBefore != auction.EndsAt)
            BidEventHelper.CreateAuctionExtendedMessage(context, auction, now);
        
        await context.SaveChangesAsync(ct);

        return Result.Ok(auction);
    }
    
}