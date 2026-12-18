using System.Net;
using AuctionSystem.Tests.Integration.Helpers;

namespace AuctionSystem.Tests.Integration;
[Collection("Api")]
public class ConcurrentBiddingTests(
    ApiFactory factory) : IAsyncLifetime
{
    private readonly DataSeeder _seeder = new (factory.Services);
    private readonly TestDb _dbSnapshot = new (factory.Services);
    private readonly TestApi _api = new (factory.CreateClient());
    
    public async ValueTask InitializeAsync() =>
        await factory.ResetDatabaseAsync();

    public ValueTask DisposeAsync() =>
        ValueTask.CompletedTask;

    [Theory]
    [InlineData("Pessimistic")]
    [InlineData("Optimistic")]
    public async Task Parallel_bids_leave_consistent_satate(string strategy)
    {
        await using var app = factory.WithWebHostBuilder(
            b => b.UseSetting("Bidding:Strategy", strategy));
        var bidders = await _seeder.BiddersAsync(100, 10000m);
        var auction = await _seeder.AuctionAsync(100m, 1m);

        await Task.WhenAll(bidders.Select((bidder, i) =>
            Task.Run(() => _api.PlaceBidAsync(auction.Id, bidder, 101m + i))));
        
        var snapshot = await _dbSnapshot.SnapshotAsync(auction.Id);
        
        Assert.Equal(200m, snapshot.CurrentPrice);
        Assert.Equal(200m, snapshot.Reservations.Sum(r => r.Amount));
        Assert.All(snapshot.Wallets, w => Assert.True(w.Avaiable >=0));
        Assert.Equal(snapshot.Bids.Select(
            x => x.Amount).Order(),
            snapshot.Bids.OrderBy(x => x.PlacedAt)
                .Select(x => x.Amount));
    }
    [Fact]
    public async Task Duplicate_bid_amount_return_409code()
    {
        var bidders = await _seeder.BiddersAsync(2, 10000m);
        var auction = await _seeder.AuctionAsync(100m, 1m);
        await _seeder.BidRowAsync(auction.Id, bidders[0].Id,101m);
        
        var response = await _api.PlaceBidAsync(auction.Id, bidders[1], 101m);
        
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Same_idempotency_key_creates_one_bid()
    {
        var bidders = await _seeder.BiddersAsync(1, 1000m);
        var auction = await _seeder.AuctionAsync(100m, 1m);
        var key = Guid.NewGuid();

        var first = await _api.PlaceBidAsync(auction.Id, bidders[0], 150m,key);
        var second = await _api.PlaceBidAsync(auction.Id, bidders[0], 150m, key);
        
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created,second.StatusCode);
        
        var snapshot = await _dbSnapshot.SnapshotAsync(auction.Id);
        Assert.Equal(1, snapshot.BidCount);
        Assert.Single(snapshot.Bids);
    }
}