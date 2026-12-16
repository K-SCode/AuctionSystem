using System.Security.Claims;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Extensions;
using FluentResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Bids;

public static class PlaceBid
{
    public static async Task<IResult> Handle(
        [AsParameters] BidRequest request,
        AppDbContext context,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
         var userId = 
             Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
         
         var wallet = await context.Wallets.SingleOrDefaultAsync(
             w => w.UserId == userId,ct);
         if(wallet == null)
             throw new DataInconsistencyException("User don't have a wallet");
         
        var auction =  await context.Auctions.SingleOrDefaultAsync(
            a => a.Id == request.AuctionId,ct);
        if(auction == null)
            return Result.Fail(new AuctionNotFoundError(request.AuctionId)).ToProblem();
        
        var check = auction.EnsureCanAcceptBid(userId, request.Body.Amount);
        if (check.IsFailed)
            return check.ToProblem();
        var reserve = wallet.Reserve(auction.Id, request.Body.Amount);
        if(reserve.IsFailed)
            return reserve.ToProblem();
        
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
            request.Body.Amount,
            DateTimeOffset.UtcNow,
            Guid.Parse(request.IdempotencyKey)));
        
        auction.AcceptBid(userId, request.Body.Amount);

        await context.SaveChangesAsync(ct);

        return TypedResults.Created($"auctions/{auction.Id}", auction);
    }
}

public record BidRequest(
    [FromRoute] Guid AuctionId,
    [FromBody] BidBody Body,
    [FromHeader(Name = "Idempotency-key")] string IdempotencyKey
    );
public record BidBody(decimal Amount);

