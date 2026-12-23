using AuctionSystem.Api.Domain;
using AuctionSystem.Tests.Integration.Helpers;

namespace AuctionSystem.Tests.Integration;

[Collection("Api")]
public class AuctionClosingTests(ApiFactory factory) : IAsyncLifetime
{
    private readonly DataSeeder _seeder = new (factory.Services);
    private readonly TestDb _dbSnapshot = new (factory.Services);
    private readonly TestApi _api = new (factory.CreateClient());


    public ValueTask DisposeAsync() => ValueTask.CompletedTask;

    public async ValueTask InitializeAsync()
    {
        await factory.ResetDatabaseAsync();
    }
  
    [Fact]
    public async Task Late_bid_extends_deadline_before_close()
    {
        var bidder = (await _seeder.BiddersAsync(1, 1000m)).First();
        var now = factory.FakeTimeProvider.GetUtcNow();
        var endAt = now.AddMinutes(20);
        var expectedEndAt = now.AddMinutes(22);
        var auction = await _seeder.AuctionAsync(10, 10m,now, endAt);
        factory.FakeTimeProvider.Advance(TimeSpan.FromMinutes(19));
        
        await _api.PlaceBidAsync(auction.Id, bidder, 100m);
        

        var snapshot = await _dbSnapshot.SnapshotAsync(auction.Id);
        Assert.Equal(expectedEndAt, snapshot.EndsAt, TimeSpan.FromSeconds(1));
    }

    [Fact]
    public async Task Auction_is_closed_in_new_time()
    {
        var bidder = (await _seeder.BiddersAsync(1, 1000m)).First();
        var now = factory.FakeTimeProvider.GetUtcNow();
        var endAt = now.AddMinutes(20);
        var auction = await _seeder.AuctionAsync(10, 10m,now, endAt);
        
        factory.FakeTimeProvider.Advance(TimeSpan.FromMinutes(22));
        
        await _api.PlaceBidAsync(auction.Id, bidder, 100m);
        
        await Task.Delay(TimeSpan.FromSeconds(3), TestContext.Current.CancellationToken);
        var snapshot = await _dbSnapshot.SnapshotAsync(auction.Id);
        Assert.Equal(AuctionStatus.Closed, snapshot.Status);
    }
}