namespace AuctionSystem.Api.Features.Bids.Service.Strategy;

public record BidPlacedEvent(
    Guid AuctionId,
    decimal Amount,
    Guid LeaderGuid,
    DateTimeOffset EndsAt,
    int Version);