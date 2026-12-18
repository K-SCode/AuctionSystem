using System.Security.Claims;
using AuctionSystem.Api.Features.Bids;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Infrastructure.Filters;

public class IdempotencyKeyFilter(AppDbContext context) : IEndpointFilter
{
    public async ValueTask<object?> InvokeAsync(
        EndpointFilterInvocationContext ctx,
        EndpointFilterDelegate next)
    {
        var request = ctx.Arguments.OfType<BidRequest>().Single();

        if (!Guid.TryParse(request.IdempotencyKey, out var key))
            return await next(ctx);

        var userId = Guid.Parse(
            ctx.HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var ct = ctx.HttpContext.RequestAborted;

        var existingsBids = await context.Bids
            .AsNoTracking()
            .FirstOrDefaultAsync(
                b => b.BidderId == userId
                     && b.IdempotencyKey == key,
                ct);
        if (existingsBids is null)
            return await next(ctx);
        if (existingsBids.AuctionId != request.AuctionId 
            || existingsBids.Amount != request.Body.Amount)
            return TypedResults.Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Idempotency-Key was already used with a different request");

        var auction = await context.Auctions.AsNoTracking()
            .SingleAsync(a => a.Id == existingsBids.AuctionId, ct);
        return TypedResults.Created($"auctions/{auction.Id}", auction);
    }
}