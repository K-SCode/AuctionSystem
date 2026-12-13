namespace AuctionSystem.Api.Features.Auth;

public record  RegisterRequest(
    string Email,
    string Password
);