namespace AuctionSystem.Api.Features.Auth;

public record LoginRequest(
    string Email,
    string Password);