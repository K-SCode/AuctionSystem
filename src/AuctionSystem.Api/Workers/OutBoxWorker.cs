using System.Text.Json;
using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Features.Bids.Helper;
using AuctionSystem.Api.Features.Bids.Service.Strategy;
using AuctionSystem.Api.Infrastructure;
using AuctionSystem.Api.RealTime;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace AuctionSystem.Api.Workers;

public class OutBoxWorker(
    IServiceScopeFactory scopeFactory,
    IHubContext<AuctionHub, IAuctionClient> hub,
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
        var now = timeProvider.GetUtcNow();
        await using var scope = scopeFactory.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await using var transaction = await context.Database.BeginTransactionAsync(stoppingToken);
                
        var messages = await context.OutboxMessages.FromSql(
                $"SELECT * FROM outbox_messages WHERE processed_at IS NULL ORDER BY id LIMIT 50 FOR UPDATE SKIP LOCKED")
            .ToListAsync(stoppingToken);

        foreach (var message in messages)
        {
            try
            {
                await SendAsync(message, stoppingToken);
                message.Process(now);
            }
            catch (Exception ex)
            {
                message.IncreaseAttemps();
            }
        }
        
        await context.SaveChangesAsync(stoppingToken);
        await transaction.CommitAsync(stoppingToken);
    }

    private Task SendAsync(OutboxMessage message, CancellationToken ct) => message.Type switch
    {
        "BidPlaced" => SendBidAsync(message.Payload),
        "OutBid" => SendOutBidAsync(message.Payload),
        "Closed" => SendAuctionClosedAsync(message.Payload),
        "Win" => SendWonAuctionAsync(message.Payload),
        "AuctionExtended" => SendAuctionExtendedAsync(message.Payload),
        _  => throw new InvalidOperationException($"Unknown outbox type {message.Type}")
    };

    private async Task SendOutBidAsync(string messagePayload)
    {
        var bidEvent = JsonSerializer.Deserialize<OutBidEvent>(messagePayload);
        await hub.Clients.Group($"user-{bidEvent!.OutBidUser}").OutBid(bidEvent);
    }

    private async Task SendBidAsync(string messagePayload)
    {
        var bidEvent = JsonSerializer.Deserialize<BidPlacedEvent>(messagePayload);
        await hub.Clients.Group($"auction-{bidEvent!.AuctionId}").BidPlaced(bidEvent);
    }
    private async Task SendAuctionClosedAsync(string messagePayload)
    {
        var closedEvent = JsonSerializer.Deserialize<AuctionClosedEvent>(messagePayload);
        await hub.Clients.Group($"auction-{closedEvent!.AuctionId}").CloseAuction(closedEvent);
    }

    private async Task SendWonAuctionAsync(string messagePayload)
    {
        var wonEvent = JsonSerializer.Deserialize<WonAuctionEvent>(messagePayload);
        await hub.Clients.Group($"user-{wonEvent!.UserId}").WonAuction(wonEvent);
    }
    private async Task SendAuctionExtendedAsync(string messagePayload)
    {
        var extendedEvent = JsonSerializer.Deserialize<AuctionExtendedEvent>(messagePayload);
        await hub.Clients.Group($"auction-{extendedEvent!.AuctionId}").AuctionExtended(extendedEvent);
    }
}