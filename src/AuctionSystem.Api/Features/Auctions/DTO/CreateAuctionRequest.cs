namespace AuctionSystem.Api.Features.Auctions.DTO;

public record CreateAuctionRequest(
    string Title,
    string Description,
    decimal StartPrice,
    decimal MinIncrement,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);