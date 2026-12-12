using AuctionSystem.Api.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuctionSystem.Api.Infrastructure.Configuration;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("wallets", table =>
            table.HasCheckConstraint(
                "ck_wallets_non_negative",
                "available >= 0 AND reserved >= 0"));

        builder.HasKey(wallet => wallet.UserId);
        builder.Property(wallet => wallet.UserId)
            .ValueGeneratedOnAdd();
        
        builder.Property(wallet => wallet.Available)
            .HasPrecision(12, 2);
        builder.Property(wallet => wallet.Reserved)
            .HasPrecision(12, 2);

        builder.Property(wallet => wallet.Version)
            .IsRowVersion();
        
        builder.HasOne(wallet => wallet.User)
            .WithOne()
            .HasForeignKey<Wallet>(wallet => wallet.UserId)
            .OnDelete(DeleteBehavior.Restrict);
        
        builder.HasMany(wallet => wallet.Reservations)
            .WithOne()
            .HasForeignKey(wallet => wallet.UserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}