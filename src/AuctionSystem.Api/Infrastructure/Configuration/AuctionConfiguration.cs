using AuctionSystem.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionSystem.Api.Infrastructure.Configuration;

public class AuctionConfiguration : IEntityTypeConfiguration<Auction>
{
    public void Configure(EntityTypeBuilder<Auction> builder)
    {
        builder.ToTable("auctions", table =>
            table.HasCheckConstraint("ck_auctions_price", "current_price >= start_price"));
        
        builder.HasKey(auction => auction.Id);
        builder.Property(auction => auction.Id)
            .ValueGeneratedOnAdd();

        builder.Property(auction => auction.SellerId)
            .IsRequired();
        
        builder.Property(auction => auction.Title)
            .HasMaxLength(256)
            .IsRequired();
        builder.Property(auction => auction.Description)
            .HasMaxLength(2000)
            .IsRequired();

        builder.Property(auction => auction.StartPrice)
            .HasPrecision(12, 2);
        builder.Property(auction => auction.MinIncrement)
            .HasPrecision(12, 2);
        builder.Property(auction => auction.CurrentPrice)
            .HasPrecision(12, 2);
        
        builder.Property(auction => auction.Status)
            .HasConversion<string>()
            .HasMaxLength(50);
        
        builder.Property(auction => auction.Version)
            .IsRowVersion();
        
        builder.HasOne(auction => auction.Seller)
            .WithMany()
            .HasForeignKey(auction => auction.SellerId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(auction => auction.HighestBidder)
            .WithMany()
            .HasForeignKey(auction => auction.HighestBidderId)
            .OnDelete(DeleteBehavior.Restrict);;
    }
}