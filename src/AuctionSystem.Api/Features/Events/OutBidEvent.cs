namespace AuctionSystem.Api.Features.Bids.Helper;

public record OutBidEvent(
    Guid AuctionId,
    Guid OutBidUser,
    decimal NewPrice,
    int Version);