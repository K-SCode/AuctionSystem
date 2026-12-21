using AuctionSystem.Api.Features.Auctions;
using AuctionSystem.Api.Features.Auctions.Get;
using Microsoft.AspNetCore.SignalR;

namespace AuctionSystem.Api.RealTime;

public class AuctionHub(IAuctionReader auctionReader) : Hub<IAuctionClient>
{
    public override async Task OnConnectedAsync()
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{Context.UserIdentifier}");
        await base.OnConnectedAsync();
    }

    public async Task<GetAuctionResponse?> JoinAuction(Guid auctionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId,$"auction-{auctionId}");
        return await auctionReader.GetAuctionAsync(auctionId);
    }

    public async Task LeaveAuction(Guid auctionId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"auction-{auctionId}");
    }
    
}

