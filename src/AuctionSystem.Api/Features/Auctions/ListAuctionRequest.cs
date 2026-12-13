using AuctionSystem.Api.Domain;

namespace AuctionSystem.Api.Features.Auctions;

public record ListAuctionRequest(
    string? Cursor,
    int Limit = 20,
    AuctionStatus Status = AuctionStatus.Active);