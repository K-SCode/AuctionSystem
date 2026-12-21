using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;

namespace AuctionSystem.Tests.UnitTests;

public class AuctionUnitTest
{
    [Fact]
    public void EnsureCanAcceptBid_AmountEqualsMinimum_Succeeds()
    {
        var auction = new Auction(
            Guid.NewGuid(),
            "test",
            "test description",
            100m,
            5m,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(1));
        var now = DateTimeOffset.UtcNow;
        
        var result = auction.EnsureCanAcceptBid(Guid.NewGuid(),130m,now);
        
        Assert.True(result.IsSuccess);
    }
    
    [Fact]
    public void EnsureCanAcceptBid_AmountBelowMinimum_ReturnsBidToLow()
    {
        var auction = new Auction(
            Guid.NewGuid(),
            "test",
            "test description",
            100m,
            5m,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(1));
        var now = DateTimeOffset.UtcNow;
        
        var result = auction.EnsureCanAcceptBid(Guid.NewGuid(),30m,now);
        
        Assert.True(result.IsFailed);
        Assert.True(result.HasError<BidToLowError>());
        
    }
    [Fact]
    public void EnsureCanAcceptBid_BidderIsSeller_ReturnsOwnAuction()
    {
        var sellerId = Guid.NewGuid();
        var auction = new Auction(
            sellerId,
            "test",
            "test description",
            100m,
            5m,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(1));
        var now = DateTimeOffset.UtcNow;
        
        var result = auction.EnsureCanAcceptBid(sellerId,30m,now);
        
        Assert.True(result.IsFailed);
        Assert.True(result.HasError<OwnAuctionError>());
    }
    [Fact]
    public void EnsureCanAcceptBid_BidderIsHighest_ReturnsAlreadyHighest()
    {
        var bidderId = Guid.NewGuid();
        var auction = new Auction(
            Guid.NewGuid(),
            "test",
            "test description",
            100m,
            5m,
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(1));
        var now = DateTimeOffset.UtcNow;
        
        auction.AcceptBid(bidderId,1000m,now);

        var result = auction.EnsureCanAcceptBid(bidderId,30m,now);
        
        Assert.True(result.IsFailed);
        Assert.True(result.HasError<AlreadyHighestBidderError>());
    }
    
    [Fact]
    public void EnsureCanAcceptBid_AuctionEnded_ReturnsAuctionClosed()
    {
        var auction = new Auction(
            Guid.NewGuid(),
            "test",
            "test description",
            100m,
            5m,
            DateTimeOffset.UtcNow.AddDays(-2),
            DateTimeOffset.UtcNow.AddDays(-1));
        var now = DateTimeOffset.UtcNow;

        var result = auction.EnsureCanAcceptBid(Guid.NewGuid(),30m,now);
        
        Assert.True(result.IsFailed);
        Assert.True(result.HasError<AuctionClosedError>());
    }
    
}