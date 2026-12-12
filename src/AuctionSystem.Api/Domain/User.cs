namespace AuctionSystem.Api.Domain;

public class User
{
    public User(string email, string passwordHash)
    {
        Id = Guid.CreateVersion7();
        Email = email;
        PasswordHash = passwordHash;
        CreatedAt = DateTimeOffset.UtcNow;
    }
    
    public Guid Id { get; private set;}
    public string Email { get; private set; }
    public string PasswordHash { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public Wallet? Wallet { get; private set; }
}