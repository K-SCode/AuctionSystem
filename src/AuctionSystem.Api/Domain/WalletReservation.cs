using AuctionSystem.Api.Domain.Errors;

namespace AuctionSystem.Api.Domain;

public class WalletReservation
{
    internal WalletReservation(Guid userId, Guid auctionId, decimal amount)
    {
        Id = Guid.CreateVersion7();
        UserId = userId;
        AuctionId = auctionId;
        Status = ReservationStatus.Active;
        if (amount <= 0)
            throw new DomainException("WalletReservation amount must be greater than zero");
        Amount = amount;
    }
    
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid AuctionId { get; private set; }
    public Auction Auction { get; private set; } = null!;
    public ReservationStatus Status { get; private set; }
    public decimal Amount { get; private set; }

    internal void Release()
    {
        EnsureIsActive();
        Status = ReservationStatus.Released;
    }

    internal void Capture()
    {
        EnsureIsActive();
        Status = ReservationStatus.Captured;
    }

    private void EnsureIsActive()
    {
        if(Status != ReservationStatus.Active)
            throw new DomainException("Reservation is not active");
    }
}