using FluentValidation;

namespace AuctionSystem.Api.Features.Auctions.Get;

public class GetAuctionRequestValidator : AbstractValidator<GetAuctionRequest>
{
    public GetAuctionRequestValidator()
    {
        RuleFor(a => a.AuctionId)
            .NotEmpty();
    }
}