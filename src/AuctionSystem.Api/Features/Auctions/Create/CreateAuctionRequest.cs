namespace AuctionSystem.Api.Features.Auctions.Create;

public record CreateAuctionRequest(
    string Title,
    string Description,
    decimal StartPrice,
    decimal MinIncrement,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);