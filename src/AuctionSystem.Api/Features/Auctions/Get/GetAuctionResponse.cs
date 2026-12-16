using AuctionSystem.Api.Domain;

namespace AuctionSystem.Api.Features.Auctions.Get;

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