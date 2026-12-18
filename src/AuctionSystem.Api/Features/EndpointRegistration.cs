using AuctionSystem.Api.Features.Auctions.Create;
using AuctionSystem.Api.Features.Auctions.Get;
using AuctionSystem.Api.Features.Auctions.List;
using AuctionSystem.Api.Features.Auth.Login;
using AuctionSystem.Api.Features.Auth.Register;
using AuctionSystem.Api.Features.Bids;
using AuctionSystem.Api.Features.Wallets;
using AuctionSystem.Api.Infrastructure.Filters;

namespace AuctionSystem.Api.Features;

public static class EndpointRegistration
{
    public static RouteGroupBuilder MapAuthEndpoints(this RouteGroupBuilder group)
    {
        group.WithTags("Auth")
            .AllowAnonymous();
        group.MapPost("/register", Register.Handle)
            .Produces<RegisterResponse>(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .AddEndpointFilter<ValidationFilter<RegisterRequest>>();

        group.MapPost("/login", Login.Handle)
            .Produces<LoginResponse>()
            .ProducesProblem(StatusCodes.Status401Unauthorized)
            .AddEndpointFilter<ValidationFilter<LoginRequest>>();

        return group;
    }

    public static RouteGroupBuilder MapAuctionEndpoints(this RouteGroupBuilder group)
    {
        group.WithTags("Auction");
        group.MapGet("/", ListAuctions.Handle)
            .AddEndpointFilter<ValidationFilter<ListAuctionRequest>>();
        group.MapGet("/{AuctionId:guid}", GetAuction.Handle)
            .Produces<GetAuctionResponse>()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .AddEndpointFilter<ValidationFilter<GetAuctionRequest>>();
        group.MapPost("/", CreateAuction.Handle)
            .RequireAuthorization()
            .Produces<Guid>(StatusCodes.Status201Created)
            .AddEndpointFilter<ValidationFilter<CreateAuctionRequest>>();
        group.MapPost("/{AuctionId:guid}/bids", PlaceBid.Handle)
            .RequireAuthorization()
            .Produces(StatusCodes.Status201Created)
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict)
            .ProducesProblem(StatusCodes.Status410Gone)
            .ProducesProblem(StatusCodes.Status422UnprocessableEntity)
            .AddEndpointFilter<ValidationFilter<BidRequest>>()
            .AddEndpointFilter<IdempotencyKeyFilter>();

        return group;
    }

    public static RouteGroupBuilder MapWalletEndpoints(this RouteGroupBuilder group)
    {
        group.WithTags("Wallet")
            .RequireAuthorization();
        group.MapGet("/", GetWallet.Handle)
            .Produces<WalletResponse>();
        group.MapPost("/deposit", WalletDeposit.Handle)
            .AddEndpointFilter<ValidationFilter<WalletDepositRequest>>();
        
        return group;
    }
}