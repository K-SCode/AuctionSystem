using AuctionSystem.Api.Domain;
using FluentResults;

namespace AuctionSystem.Api.Features.Bids.Service;

public interface IBidService
{
    Task<Result<Auction>> PlaceAsync(
        Guid userId,
        Guid AuctionId,
        decimal amount,
        Guid idempotencyKey,
        CancellationToken ct);
}