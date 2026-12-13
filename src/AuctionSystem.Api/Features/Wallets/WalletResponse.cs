using AuctionSystem.Api.Domain;

namespace AuctionSystem.Api.Features.Wallets;

public record WalletResponse(
    decimal Available,
    decimal Reserved,
    IReadOnlyCollection<ReservationItem> Reservations);
    
public record ReservationItem(
    Guid Id,
    Guid UserId,
    Guid AuctionId,
    string AuctionTitle,
    ReservationStatus Status,
    decimal Amount);