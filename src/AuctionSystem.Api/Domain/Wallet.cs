using AuctionSystem.Api.Domain.Errors;
using FluentResults;

namespace AuctionSystem.Api.Domain;

public class Wallet
{
    public Wallet(Guid userId)
    {
        UserId = userId;
        Available = 0m;
        Reserved = 0m;
    }
    public Guid UserId {get; private set;}
    public User User { get; private set; } = null!;
    public decimal Available {get; private set;}
    public decimal Reserved {get; private set;}
    public uint Version {get; private set;}

    private readonly List<WalletReservation> _reservations = [];
    public IReadOnlyCollection<WalletReservation> Reservations => _reservations;

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Wallet deposit amount must be greater than zero");
        
        Available += amount;
    }

    public Result Reserve(Guid auctionId, decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Wallet Reserve amount must be greater than zero");
        if (Available < amount)
            return Result.Fail(new InsufficientFoundsError());
        
        Available -= amount;
        Reserved += amount;
        _reservations.Add(new WalletReservation(UserId, auctionId, amount));
        return Result.Ok();
    }

    public void Release(Guid auctionId)
    {
        var reservation = _reservations.SingleOrDefault(x => 
            x.AuctionId == auctionId
            && x.Status == ReservationStatus.Active) 
            ?? throw new DomainException("No active reservation for this bid");

        reservation.Release();
        Available += reservation.Amount;
        Reserved -= reservation.Amount;
    }

    public void Pay(Guid auctionId)
    {
        var reservation = _reservations.Single(x => x.AuctionId == auctionId && x.Status == ReservationStatus.Active);
        Reserved -= reservation.Amount;
        reservation.Capture();
    }
}