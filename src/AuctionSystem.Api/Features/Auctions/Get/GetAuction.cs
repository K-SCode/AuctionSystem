using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Extensions;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auctions.Get;

public static class GetAuction
{
    public static async Task<IResult> Handle(
        [AsParameters] GetAuctionRequest request,
        IAuctionReader auctionReader,
        CancellationToken ct
    )
    {
        var auction = await auctionReader.GetAuctionAsync(request.AuctionId,ct);

        if (auction == null)
            return Result.Fail(new AuctionNotFoundError(request.AuctionId)).ToProblem();
        
        return TypedResults.Ok(auction);
    }
}

public record BidItem(decimal Amount, DateTimeOffset PlacedAt);