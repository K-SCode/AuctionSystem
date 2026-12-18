using System.Security.Claims;
using AuctionSystem.Api.Features.Bids.Service;
using AuctionSystem.Api.Infrastructure.Extensions;

namespace AuctionSystem.Api.Features.Bids;

public static class PlaceBid
{
    public static async Task<IResult> Handle(
        [AsParameters] BidRequest request,
        IBidService bidService,
        ClaimsPrincipal user,
        CancellationToken ct)
    {
         var userId = Guid.Parse(
             user.FindFirstValue(ClaimTypes.NameIdentifier)!);

         var idempotencyKey = Guid.Parse(request.IdempotencyKey);

         var result = await bidService.PlaceAsync(
             userId,
             request.AuctionId,
             request.Body.Amount,
             idempotencyKey,
             ct);

        if (result.IsFailed)
            return result.ToProblem();
         
        return TypedResults.Created($"auctions/{result.Value.Id}", result.Value);
    }
}


