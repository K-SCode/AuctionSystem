using FluentResults;

namespace AuctionSystem.Api.Domain.Errors;

public class DomainError(string code, string message) : Error(message)
{
    public string Code { get; } = code;
}

public sealed class AuctionNotFoundError(Guid id) : DomainError("auction.not_found", $"Auction {id} not found");
public sealed class AuctionClosedError(Guid id) : DomainError("auction.closed", $"Auction {id} is closed");
public sealed class BidToLowError(decimal min) : DomainError("Bid.to_low", $"Minimum bid is {min}");
public sealed class AlreadyHighestBidderError() : DomainError("bid.already_highest", $"The bidder is already highest");
public sealed class OwnAuctionError() : DomainError("bid.own_auction", "You cannot bid your own auction");
public sealed class InsufficientFoundsError() : DomainError("wallet.insufficient_funds", "Not enough available funds");
public sealed class EmailTokenError() : DomainError("auth.email_token", "Email token already registered");
public sealed class InvalidCredentialsError() : DomainError("auth.invalid_credentials", "Invalid email or password");
public sealed class BidConflictError() : DomainError("bid.conflict", "Auction changed, retry with a new amount");
public sealed class AuctionNotStartError(DateTimeOffset startsAt) : DomainError("auction.not_start", $"Auction start at {startsAt}");