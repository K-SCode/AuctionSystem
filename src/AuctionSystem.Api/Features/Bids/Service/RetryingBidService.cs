using AuctionSystem.Api.Domain;
using FluentResults;
using Polly.Registry;

namespace AuctionSystem.Api.Features.Bids.Service;

public class RetryingBidService(
    IServiceScopeFactory scopes,
    ResiliencePipelineProvider<string> pipelines) : IBidService
{
    public async Task<Result<Auction>> PlaceAsync(Guid userId, Guid auctionId, decimal amount, Guid idempotencyKey, CancellationToken ct)
    {
        var pipeline = pipelines.GetPipeline("bid-db");

        return await pipeline.ExecuteAsync(async token =>
        {
            await using var scope = scopes.CreateAsyncScope();
            var inner = scope.ServiceProvider.GetRequiredKeyedService<IBidService>("retry-bid");
            return await inner.PlaceAsync(userId, auctionId, amount, idempotencyKey, token);
        }, ct);
    }
}