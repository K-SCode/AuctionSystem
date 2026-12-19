using AuctionSystem.Api.Features.Auctions.Get;

namespace AuctionSystem.Api.Features.Auctions;

public interface IAuctionReader
{
    Task<GetAuctionResponse?> GetAuctionAsync(
        Guid auctionId,
        CancellationToken ct = default);
}