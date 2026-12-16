using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.Infrastructure.Extensions;
using FluentResults;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auctions;

public static class GetAuction
{
    public static async Task<IResult> Handle(
        [AsParameters] GetAuctionRequest request,
        AppDbContext dbContext,
        CancellationToken ct
    )
    {
        var query = dbContext.Auctions.AsNoTracking()
            .Where(a => a.Id == request.AuctionId);
        var auction = await  query.Select(a => new GetAuctionResponse(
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
            dbContext.Bids
                .Where(b => b.AuctionId == a.Id)
                .OrderByDescending(b => b.PlacedAt)
                .Take(10)
                .Select(b => new BidItem(b.Amount, b.PlacedAt))
                .ToList()))
            .FirstOrDefaultAsync(ct);

        if (auction == null)
            return Result.Fail(new AuctionNotFoundError(request.AuctionId)).ToProblem();
        
        return TypedResults.Ok(auction);
    }
}

public record BidItem(decimal Amount, DateTimeOffset PlacedAt);
public record GetAuctionResponse(
    Guid Id,
    string Title,
    string Description,
    decimal StartPrice,
    decimal MinIncrement,
    decimal CurrentPrice,
    int BidCount,
    AuctionStatus Status,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    DateTimeOffset? ClosedAt,
    IReadOnlyList<BidItem> Bids);
public record GetAuctionRequest(Guid AuctionId);