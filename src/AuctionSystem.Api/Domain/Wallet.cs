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
        if (amount < 0)
            throw new ArgumentOutOfRangeException("Amount cannot be negative");
        
        Available += amount;
    }
}