using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Features.Bids.Helper;
using AuctionSystem.Api.Infrastructure;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Bids.Service.Strategy;

public class PessimisticBidService(AppDbContext context, TimeProvider timeProvider) : IBidService
{
    public async Task<Result<Auction>> PlaceAsync(
        Guid userId,
        Guid auctionId,
        decimal amount,
        Guid idempotencyKey,
        CancellationToken ct)
    {
        var now = timeProvider.GetUtcNow();
        await using var transaction = await context.Database.BeginTransactionAsync(ct);
        await context.Database.ExecuteSqlRawAsync("SET LOCAL lock_timeout = '5s'",
            ct);
        
        var auction = (await context.Auctions.FromSql(
                $"SELECT *, xmin FROM auctions WHERE id = {auctionId} FOR UPDATE")
            .ToListAsync(ct))
            .SingleOrDefault();
        if(auction == null)
            return Result.Fail(new AuctionNotFoundError(auctionId));

        var ids = UserIds(userId,
            auction.HighestBidderId);
        var check = auction.EnsureCanAcceptBid(
            userId,
            amount,
            now);
        if (check.IsFailed)
            return check;
        
        var wallets = await context.Wallets
            .FromSql($"SELECT *, xmin FROM wallets WHERE user_id = ANY({ids}) Order BY user_id FOR UPDATE")
            .ToListAsync(ct);
        
        
        var userWallet = wallets.SingleOrDefault(
                 w => w.UserId == userId) 
             ?? throw new DataInconsistencyException("User don't have a wallet");
        
        var reserve = userWallet.Reserve(auction.Id,
            amount);
        if(reserve.IsFailed)
            return reserve;
        if (auction.HighestBidderId is not null)
        {
            var previousBidderWallet = wallets.SingleOrDefault(
                    w => w.UserId == auction.HighestBidderId)
                ?? throw new DataInconsistencyException("Previous bid leader has no wallet");
            
            await context.Entry(previousBidderWallet)
                .Collection(w => w.Reservations)
                .Query()
                .Where(r => r.AuctionId == auction.Id && r.Status == ReservationStatus.Active)
                .LoadAsync(ct);
            
            previousBidderWallet.Release(auction.Id);
            
        }

        var bid = new Bid(
            userId,
            auction.Id,
            amount,
            DateTimeOffset.UtcNow,
            idempotencyKey);
        context.Bids.Add(bid);
        
        var previousBidderId = auction.HighestBidderId;
        var endsAtBefore = auction.EndsAt;
        auction.AcceptBid(
            userId,
            amount,
            now);

        BidEventHelper.CreateBidPlaceMessage(context, userId, amount, auction,now);
        
        if (previousBidderId is not null)
        {
            BidEventHelper.CreateOutBidMessage(context, amount, auction, previousBidderId,now);
        }
        if(endsAtBefore != auction.EndsAt)
            BidEventHelper.CreateAuctionExtendedMessage(context, auction, now);
        await context.SaveChangesAsync(ct);
        await context.Database.CommitTransactionAsync(ct);

        return Result.Ok(auction);
    }


    private static Guid[] UserIds(Guid userId, Guid? highestBidderId)
    {
        return [.. new[] { userId, highestBidderId ?? userId }.Distinct()];
    }
}