using AuctionSystem.Api.Domain.Errors;
using FluentResults;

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
            throw new DomainException("Start auction price must be equal or greater than 0");
        StartPrice = startPrice;
        CurrentPrice = startPrice;
        
        if (minIncrement <= 0)
            throw new DomainException("Min increment must be greater than zero");
        MinIncrement = minIncrement;

        Status = AuctionStatus.Active;
        
        if(endsAt <= startsAt)
            throw new DomainException("End date must be greater than start date");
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


    public void AcceptBid(Guid bidderId, decimal amount, DateTimeOffset now)
    {
        if(EndsAt - now <= TimeSpan.FromMinutes(2))
            EndsAt = EndsAt.AddMinutes(2);
        CurrentPrice = amount;
        HighestBidderId = bidderId;
        BidCount++;
    }

    public Result EnsureCanAcceptBid(Guid bidderId, decimal amount, DateTimeOffset now)
    {
        if (Status != AuctionStatus.Active || now >= EndsAt)
            return Result.Fail(new AuctionClosedError(Id));
        if (now < StartsAt)
            return Result.Fail(new AuctionNotStartError(StartsAt));
        if (HighestBidderId == bidderId)
            return Result.Fail(new AlreadyHighestBidderError());
        if (SellerId == bidderId)
            return Result.Fail(new OwnAuctionError());
        
        var minimum = CurrentPrice + MinIncrement;
        if (amount < minimum)
            return Result.Fail(new BidToLowError(minimum));
        
        return Result.Ok();
    }

    public Guid? Close(DateTimeOffset closedAt)
    {
        Status = AuctionStatus.Closed;
        ClosedAt = closedAt;
        return HighestBidderId;
    }
}