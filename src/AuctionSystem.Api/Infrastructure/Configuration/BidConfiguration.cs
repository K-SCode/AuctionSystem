using AuctionSystem.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionSystem.Api.Infrastructure.Configuration;

public class BidConfiguration : IEntityTypeConfiguration<Bid>
{
    public void Configure(EntityTypeBuilder<Bid> builder)
    {
        builder.ToTable("bids");
        
        builder.HasKey(bid => bid.Id);
        builder.Property(bid => bid.Id)
            .ValueGeneratedNever();

        builder.Property(bid => bid.Amount)
            .HasPrecision(12, 2);
        
        builder.HasIndex(bid => new { bid.AuctionId, bid.Amount }).IsUnique();
        builder.HasIndex(bid => new { bid.BidderId, bid.IdempotencyKey }).IsUnique();
        builder.HasIndex(bid => new {bid.AuctionId, bid.PlacedAt}).IsDescending(false,true);
        
        builder.HasOne(bid => bid.Bidder)
            .WithMany()
            .HasForeignKey(bid => bid.BidderId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(bid => bid.Auction)
            .WithMany()
            .HasForeignKey(bid => bid.AuctionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}