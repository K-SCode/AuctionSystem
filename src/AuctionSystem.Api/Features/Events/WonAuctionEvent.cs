namespace AuctionSystem.Api.Features.Bids.Helper;

public record WonAuctionEvent(Guid AuctionId, Guid UserId, decimal AmountToPay);