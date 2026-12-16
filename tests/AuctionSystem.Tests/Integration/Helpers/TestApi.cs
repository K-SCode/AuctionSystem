using System.Net.Http.Headers;

namespace AuctionSystem.Tests.Integration.Helpers;

public class TestApi(HttpClient client)
{
    public Task<HttpResponseMessage> PlaceBidAsync(
        Guid auctionId,
        TestUser bidder,
        decimal amount,
        Guid? idempotencyKey = null)
    {
        var request = new HttpRequestMessage(
            HttpMethod.Post,
            $"api/auctions/{auctionId}/bids")
        {
            Content = JsonContent.Create(new { amount })
        };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", bidder.Token);
        request.Headers.Add("Idempotency-Key", (idempotencyKey ?? Guid.NewGuid()).ToString());

        return client.SendAsync(request);
    }
}