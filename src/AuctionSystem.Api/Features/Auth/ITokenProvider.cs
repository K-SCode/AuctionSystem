using AuctionSystem.Api.Domain;

namespace AuctionSystem.Api.Features.Auth;

public interface ITokenProvider
{
    string Create(User user);
}