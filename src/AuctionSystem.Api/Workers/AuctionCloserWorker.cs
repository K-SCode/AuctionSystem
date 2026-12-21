using System.Text.Json;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features.Bids.Helper;
using AuctionSystem.Api.Infrastructure;

using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Workers;

public class AuctionCloserWorker(
    IServiceScopeFactory scopesFactory,
    TimeProvider timeProvider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var timer = new PeriodicTimer(TimeSpan.FromSeconds(1));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await ProcessAsync(stoppingToken);
            }
            catch(Exception ex)
            {
                
            }
        }
    }

    private async Task ProcessAsync(CancellationToken stoppingToken)
    {
        await using var scope =scopesFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await context.Database.BeginTransactionAsync(stoppingToken);
        var now = timeProvider.GetUtcNow();
        
        var auctionsToStop = await context.Auctions.FromSql(
            $"""
             SELECT *,xmin FROM auctions a
             WHERE ends_at <= {now} AND status = {nameof(AuctionStatus.Active)} 
             ORDER BY ends_at 
             LIMIT 20
             FOR UPDATE SKIP LOCKED
             """)
            .ToListAsync(stoppingToken);
        foreach (var auction in auctionsToStop)
        {
            var winnerId = auction.Close(now);
            var closedMessage = new AuctionClosedEvent(auction.Id, auction.CurrentPrice, now);
            var jsonClosed = JsonSerializer.Serialize(closedMessage);
            context.OutboxMessages.Add(new OutboxMessage("Closed",jsonClosed,now));
            
            if (winnerId is not null)
            {
                var wallet = await context.Wallets.FromSql(
                    $"SELECT *, xmin FROM wallets WHERE user_id = {winnerId} FOR UPDATE")
                    .SingleAsync(stoppingToken);
                
                await context.Entry(wallet)
                    .Collection(w => w.Reservations)
                    .Query()
                    .Where(r => r.AuctionId == auction.Id)
                    .LoadAsync(stoppingToken);
                
                wallet.Pay(auction.Id);
                
                var winMessage = new WonAuctionEvent(auction.Id,winnerId.Value,auction.CurrentPrice);
                var jsonWin = JsonSerializer.Serialize(winMessage);
                context.OutboxMessages.Add(new OutboxMessage("Win",jsonWin,now));
            }
        }
        
        await context.SaveChangesAsync(stoppingToken);
        await transaction.CommitAsync(stoppingToken);
    }

   
}