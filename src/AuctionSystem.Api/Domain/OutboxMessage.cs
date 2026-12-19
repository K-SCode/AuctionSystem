using System.Diagnostics;

namespace AuctionSystem.Api.Domain;

public class OutboxMessage
{
    public OutboxMessage(string type, string payload)
    {
        Id = Guid.CreateVersion7();
        Type = type;
        Payload = payload;
        CreatedAt = DateTimeOffset.UtcNow;
    }
    public Guid Id { get; private set; }
    public string Type { get; private set; }
    public string Payload { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ProcessedAt { get; private set; }
    public int Attempts { get; private set; }

    public void Process()
    {
        ProcessedAt = DateTimeOffset.UtcNow;
    }

    public void IncreaseAttemps()
    {
        Attempts++;
    }
}