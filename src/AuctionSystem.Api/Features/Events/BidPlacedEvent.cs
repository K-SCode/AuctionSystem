namespace AuctionSystem.Api.Features.Bids.Helper;

public record BidPlacedEvent(
    Guid AuctionId,
    decimal Amount,
    Guid LeaderGuid,
    DateTimeOffset EndsAt,
    int Version);