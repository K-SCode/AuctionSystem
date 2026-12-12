using AuctionSystem.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionSystem.Api.Infrastructure.Configuration;

public class WalletReservationConfiguration : IEntityTypeConfiguration<WalletReservation>
{
    public void Configure(EntityTypeBuilder<WalletReservation> builder)
    {
        builder.ToTable("wallet_reservations");
        
        builder.HasKey(wr => wr.Id);
        builder.Property(wr => wr.Id)
            .ValueGeneratedOnAdd();

        builder.Property(wr => wr.Status)
            .HasConversion<string>()
            .HasMaxLength(50);
        builder.Property(wr => wr.Amount)
            .HasPrecision(12, 2);

        builder.HasIndex(wr => new { wr.UserId, wr.AuctionId })
            .IsUnique()
            .HasFilter("status = 'Active'");
        
        builder.HasOne(wr => wr.Auction)
            .WithMany()
            .HasForeignKey(wr => wr.AuctionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}