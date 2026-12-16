using AuctionSystem.Api.Domain.Errors;

namespace AuctionSystem.Api.Domain;

public class Bid
{
    public Bid(Guid bidderId, Guid auctionId, decimal amount, DateTimeOffset placedAt, Guid idempotencyKey)
    {
        Id = Guid.CreateVersion7();
        BidderId = bidderId;
        AuctionId = auctionId;
        
        if(amount <=0)
            throw new DomainException("Bid amount cannot be equal or less than zero");
        Amount = amount;

        PlacedAt = placedAt;
        if(idempotencyKey == Guid.Empty)
            throw new DomainException("IdempotencyKey must not be empty");
        IdempotencyKey = idempotencyKey;
        
    }
    
    public Guid Id { get; private set; }
    public Guid BidderId { get; private set; }
    public User Bidder { get; private set; } = null!;
    public Guid AuctionId { get; private set; }
    public Auction Auction { get; private set; } = null!;
    public decimal Amount { get; private set; }
    public DateTimeOffset PlacedAt { get; private set; }
    public Guid IdempotencyKey { get; private set; }
}