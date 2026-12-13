using System.Security.Claims;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Infrastructure;

namespace AuctionSystem.Api.Features.Auctions;

public static class CreateAuction
{
    public static async Task<Guid> Handle(
        CreateAuctionRequest request,
        ClaimsPrincipal user,
        AppDbContext dbContext,
        CancellationToken ct)
    {
        var sellerId = Guid.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var auction = new Auction(
            sellerId,
            request.Title,
            request.Description,
            request.StartPrice,
            request.MinIncrement,
            request.StartsAt,
            request.EndsAt
        );
        
        dbContext.Auctions.Add(auction);
        try
        {
            await dbContext.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Unable to save auction", ex);
        }
        
        return auction.Id;
    }
}

public record CreateAuctionRequest(
    string Title,
    string Description,
    decimal StartPrice,
    decimal MinIncrement,
    DateTimeOffset StartsAt,
    DateTimeOffset EndsAt);