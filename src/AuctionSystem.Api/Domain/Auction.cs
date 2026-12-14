namespace AuctionSystem.Api.Domain;

public class Auction
{

    public Auction(
        Guid sellerId,
        string title,
        string description,
        decimal startPrice,
        decimal minIncrement,
        DateTimeOffset startsAt,
        DateTimeOffset endsAt)
    {
        
        Id = Guid.CreateVersion7();
        SellerId = sellerId;
        
        Title = title;
        Description = description;
        if(startPrice < 0)
            throw new ArgumentException("Start price cannot be negative");
        StartPrice = startPrice;
        CurrentPrice = startPrice;
        
        if (minIncrement <= 0)
            throw new ArgumentException("Min increment must be greater than zero");
        MinIncrement = minIncrement;

        Status = AuctionStatus.Active;
        
        if(endsAt <= startsAt)
            throw new ArgumentException("Ends at must be greater than starts at");
        StartsAt = startsAt;
        EndsAt = endsAt;
    }
    
    public Guid Id {get; private set;}
    public Guid SellerId {get; private set;}
    public User Seller { get; private set; } = null!;
    public string Title { get; private set; }
    public string Description { get; private set; }
    public decimal StartPrice { get; private set; }
    public decimal MinIncrement { get; private set; }
    public decimal CurrentPrice { get; private set; }
    public Guid? HighestBidderId { get; private set; }
    public User? HighestBidder {get; private set;}
    public int BidCount { get; private set; }
    public AuctionStatus Status { get; private set; }
    public DateTimeOffset StartsAt { get; private set; }
    public DateTimeOffset EndsAt { get; private set; }
    public DateTimeOffset? ClosedAt {get; private set;}
    public uint Version {get; private set;}


    public void AcceptBid(Guid bidderId, decimal amount)
    {
        CurrentPrice = amount;
        HighestBidderId = bidderId;
        BidCount++;
    }

    public void EnsureCanAcceptBid(Guid bidderId, decimal amount)
    {
        if (Status != AuctionStatus.Active || DateTimeOffset.UtcNow >= EndsAt)
            throw new InvalidOperationException("Cannot accept bid");
        if(HighestBidderId == bidderId)
            throw new InvalidOperationException("Cannot accept bid (You are the highest bidder)");
        if(SellerId == bidderId)
            throw new InvalidOperationException("Cannot accept bid (it's your auction)");
        
        var minimum = CurrentPrice + MinIncrement;
        if (amount < minimum)
            throw new InvalidOperationException("Invalid amount");
    }
}