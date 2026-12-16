using AuctionSystem.Api.Features.Auctions.DTO;
using FluentValidation;

namespace AuctionSystem.Api.Features.Auctions.Create;

public class CreateAuctionValidator : AbstractValidator<CreateAuctionRequest>
{
    public CreateAuctionValidator()
    {
        RuleFor(a => a.Title)
            .NotEmpty()
            .MaximumLength(256);
        RuleFor(a => a.Description)
            .NotNull()
            .MaximumLength(2000);
        RuleFor(a => a.StartPrice)
            .GreaterThanOrEqualTo(0)
            .PrecisionScale(12, 2, false);
        RuleFor(a => a.MinIncrement)
            .GreaterThan(0)
            .PrecisionScale(12, 2, false);
        RuleFor(a => a.StartsAt)
            .NotEmpty();
        RuleFor(a => a.EndsAt)
            .NotEmpty()
            .GreaterThan(a => a.StartsAt);
    }
}