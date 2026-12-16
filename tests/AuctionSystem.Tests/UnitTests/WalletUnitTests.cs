using AuctionSystem.Api.Domain;
using AuctionSystem.Api.Domain.Errors;

namespace AuctionSystem.Tests.UnitTests;

public class WalletUnitTests
{
    [Fact]
    public void Reserve_EnoughFounds_MoveMoneyToReserved()
    {
        var wallet = new Wallet(Guid.NewGuid());
        wallet.Deposit(1000m);

        var result = wallet.Reserve(Guid.NewGuid(), 100m);
        
        Assert.True(result.IsSuccess);
    }
    
    [Fact]
    public void Reserve_InsufficientFunds_ReturnsErrorAndKeppsState()
    {
        var wallet = new Wallet(Guid.NewGuid());

        var result = wallet.Reserve(Guid.NewGuid(), 100m);
        
        Assert.True(result.IsFailed);
        Assert.True(result.HasError<InsufficientFoundsError>());
    }
    
    [Fact]
    public void Release_ActiveReservation_ReturnsFunds()
    {
        var auctionId = Guid.NewGuid();
        var wallet = new Wallet(Guid.NewGuid());
        wallet.Deposit(1000m);
        wallet.Reserve(auctionId, 100m);

        wallet.Release(auctionId);
        
        Assert.Equal(1000m,wallet.Available);
        Assert.Equal(0m,wallet.Reserved);
        var reservation = Assert.Single(wallet.Reservations);
        Assert.Equal(ReservationStatus.Released, reservation.Status);
    }
}