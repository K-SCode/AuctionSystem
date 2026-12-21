namespace AuctionSystem.Api.Features.Bids.Helper;

public record AuctionClosedEvent(Guid AuctionId, decimal FinalPrice, DateTimeOffset ClosedAt);