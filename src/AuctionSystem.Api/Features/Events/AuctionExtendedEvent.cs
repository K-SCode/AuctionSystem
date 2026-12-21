namespace AuctionSystem.Api.Features.Bids.Helper;

public record AuctionExtendedEvent(Guid AuctionId,DateTimeOffset EndsAt, int Version);