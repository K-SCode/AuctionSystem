using Microsoft.AspNetCore.Mvc;

namespace AuctionSystem.Api.Features.Bids;

public record BidRequest(
    [FromRoute] Guid AuctionId,
    [FromBody] BidBody Body,
    [FromHeader(Name = "Idempotency-key")] string IdempotencyKey
);
public record BidBody(decimal Amount);
