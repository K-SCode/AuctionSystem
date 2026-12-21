using AuctionSystem.Api.Features.Bids.Helper;
using AuctionSystem.Api.Features.Bids.Service.Strategy;

namespace AuctionSystem.Api.RealTime;

public interface IAuctionClient
{
    Task BidPlaced(BidPlacedEvent bidEvent);
    Task OutBid(OutBidEvent bidEvent);
    Task CloseAuction(AuctionClosedEvent closedEvent);
    Task WonAuction(WonAuctionEvent wonEvent);
    Task AuctionExtended(AuctionExtendedEvent extendedEvent);
}