namespace AuctionSystem.Api.Domain.Errors;

public sealed class DomainException(string message) : Exception(message);
public sealed class DataInconsistencyException(string message) : Exception(message);