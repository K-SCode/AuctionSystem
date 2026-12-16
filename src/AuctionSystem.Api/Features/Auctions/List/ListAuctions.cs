using AuctionSystem.Api.Features.Auctions.DTO;
using AuctionSystem.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Features.Auctions.List;

public static class ListAuctions
{
    public static async Task<PageResponse> Handle(
        [AsParameters] ListAuctionRequest request,
        AppDbContext dbContext,
        CancellationToken ct)
    {
        var query = dbContext.Auctions.AsNoTracking().Where(
            a => a.Status == request.Status);

        if (request.Cursor is not null)
        {
            if(!Cursor.TryDecode(request.Cursor, out var cursor))
                throw new ArgumentException("invalid cursor", nameof(request.Cursor));
            query = query.Where(a =>
                a.StartsAt < cursor.StartsAt
                || (a.StartsAt == cursor.StartsAt && a.Id.CompareTo(cursor.Id) < 0));
        }

        var items = await query.OrderByDescending(a => a.StartsAt)
            .ThenByDescending(a => a.Id)
            .Take(request.Limit + 1)
            .Select(a =>
                new ListAuctionItem(
                    a.Id,
                    a.Title,
                    a.StartPrice,
                    a.CurrentPrice,
                    a.Status,
                    a.StartsAt,
                    a.EndsAt,
                    a.ClosedAt))
            .ToListAsync(ct);
        
        bool hasMore = items.Count > request.Limit;
        
        if (hasMore)
        {
            items.RemoveAt(items.Count - 1);
        }
        
        var next = hasMore ? Cursor.Encode(items[^1].StartsAt , items[^1].Id) : null;
        return new PageResponse(items, next, hasMore);
    }
}