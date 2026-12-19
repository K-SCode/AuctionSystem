namespace AuctionSystem.Api.Features.Bids.Service.Strategy;

public record OutBidEvent(
    Guid AuctionId,
    Guid OutBidUser,
    decimal NewPrice,
    int Version);