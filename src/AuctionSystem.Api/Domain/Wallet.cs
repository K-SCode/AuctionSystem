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
            throw new ArgumentOutOfRangeException("Amount cannot be negative");
        
        Available += amount;
    }

    public void Reserve(Guid auctionId, decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException("Amount cannot be negative");
        if(Available < amount)
            throw new InvalidOperationException("You don't have enough money");
        Available -= amount;
        Reserved += amount;
        _reservations.Add(new WalletReservation(UserId, auctionId, amount));
    }

    public void Release(Guid auctionId)
    {
        var reservation = _reservations.SingleOrDefault(x => 
            x.AuctionId == auctionId
            && x.Status == ReservationStatus.Active) 
            ?? throw new InvalidOperationException("No active reservation for this bid");

        reservation.Release();
        Available += reservation.Amount;
        Reserved -= reservation.Amount;
    }
}