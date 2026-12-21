using System.Text.Json;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features.Bids.Service.Strategy;
using AuctionSystem.Api.Infrastructure;

namespace AuctionSystem.Api.Features.Bids.Helper;

internal class BidEventHelper()
{
    internal static void CreateBidPlaceMessage(AppDbContext context,
        Guid userId,
        decimal amount,
        Auction auction,
        DateTimeOffset now)
    {
        var bidPlacedEvent = new BidPlacedEvent(auction.Id,
            amount,
            userId,
            auction.EndsAt,
            auction.BidCount);
        
        var bidPlacedJson = JsonSerializer.Serialize(bidPlacedEvent);
        var bidPlacedMessage = new OutboxMessage("BidPlaced",
            bidPlacedJson,now);
        context.OutboxMessages.Add(bidPlacedMessage);
    }
    internal static void CreateOutBidMessage(AppDbContext context,
        decimal amount,
        Auction auction,
        Guid? previousBidderId,
        DateTimeOffset now)
    {
        var outBidEvent = new OutBidEvent(auction.Id,
            previousBidderId.Value,
            amount,
            auction.BidCount);
        var outBidJson = JsonSerializer.Serialize(outBidEvent);
        var outBidMessage = new OutboxMessage("OutBid", outBidJson,now);
        context.OutboxMessages.Add(outBidMessage);
    }
    
    internal static void CreateAuctionExtendedMessage(
        AppDbContext context, Auction auction, DateTimeOffset now)
    {
        var extendedEvent = new AuctionExtendedEvent(auction.Id, auction.EndsAt, auction.BidCount);
        context.OutboxMessages.Add(new OutboxMessage(
            "AuctionExtended",
            JsonSerializer.Serialize(extendedEvent),
            now));
    }
}