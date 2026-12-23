using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features.Auth;
using AuctionSystem.Api.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace AuctionSystem.Tests.Integration.Helpers;

public class DataSeeder(IServiceProvider services)
{
    public async Task<List<TestUser>> BiddersAsync(int count, decimal balance)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var tokens = scope.ServiceProvider.GetRequiredService<ITokenProvider>();
        
        var bidders = new List<TestUser>(count);
        for (int i = 0; i < count; i++)
        {
            var user = new User($"usertest{i}@test.com", "qazwsxedc!");
            var wallet = new Wallet(user.Id);
            wallet.Deposit(balance);
            db.Users.Add(user);
            db.Wallets.Add(wallet);
            bidders.Add(new TestUser(user.Id, tokens.Create(user)));
        }
        
        await db.SaveChangesAsync();
        return bidders;
    }

    public async Task<Auction> AuctionAsync(
        decimal startPrice,
        decimal minIncrement,
        DateTimeOffset? startAt = null,
        DateTimeOffset? endAt = null)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var seller = new User("bidder@test.com", "qazwsxedc");
        var wallet = new Wallet(seller.Id);
        var auction = new Auction(
            seller.Id,
            "Test title",
            "Test Description",
            startPrice,
            minIncrement,
            startAt ?? DateTimeOffset.UtcNow,
            endAt ??DateTimeOffset.UtcNow.AddDays(1));
        
        db.Users.Add(seller);
        db.Wallets.Add(wallet);
        db.Auctions.Add(auction);
        await db.SaveChangesAsync();
        return auction;
    }

    public async Task BidRowAsync(Guid auctionId, Guid bidderId, decimal amount)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        db.Bids.Add(new Bid(bidderId, auctionId, amount,DateTimeOffset.UtcNow,Guid.NewGuid()));
        await db.SaveChangesAsync();
    }
}

public record TestUser(Guid Id, string Token);