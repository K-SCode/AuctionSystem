using System.Security.Claims;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Bids;

public static class PlaceBid
{
    public static async Task Handle(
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
             throw new InvalidOperationException("You don't have a wallet");
         
        var auction =  await context.Auctions.SingleOrDefaultAsync(
            a => a.Id == request.AuctionId,ct);
        if(auction == null)
            throw new InvalidOperationException("Auction not find");
        
        auction.EnsureCanAcceptBid(userId, request.Body.Amount);
        wallet.Reserve(auction.Id, request.Body.Amount);

        if (auction.HighestBidderId is not null)
        {
            var previousWallet = await context.Wallets.Include(w =>
                    w.Reservations.Where(
                        r => r.AuctionId == auction.Id 
                                && r.Status == ReservationStatus.Active))
                .SingleOrDefaultAsync(w => w.UserId == auction.HighestBidderId, ct)
                ?? throw new InvalidOperationException("Previous leader has no wallet");
            
            previousWallet.Release(auction.Id);
        }
        
        context.Bids.Add(new Bid(
            userId,
            auction.Id,
            request.Body.Amount,
            DateTimeOffset.UtcNow,
            Guid.Parse(request.IdempotencyKey)));
        
        auction.AcceptBid(userId, request.Body.Amount);

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch (Exception e)
        {
            throw new InvalidOperationException("Application cannot save your bid, try again", e);
        }
        
    }
}

public record BidRequest(
    [FromRoute] Guid AuctionId,
    [FromBody] BidBody Body,
    [FromHeader(Name = "Idempotency-key")] string IdempotencyKey
    );
public record BidBody(decimal Amount);