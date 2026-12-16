namespace AuctionSystem.Api.Features.Auth.Register;

public record  RegisterRequest(
    string Email,
    string Password
);