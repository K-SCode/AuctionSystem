using AuctionSystem.Api.Domain;

namespace AuctionSystem.Api.Features.Auctions.List;

public record PageResponse(IReadOnlyCollection<ListAuctionItem> Items, string? Cursor, bool HasMore);

public record ListAuctionItem(
    Guid Id,
    string Title,
    decimal StartPrice,
    decimal CurrentPrice,
    AuctionStatus Status,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt,
    DateTimeOffset? ClosedAt);