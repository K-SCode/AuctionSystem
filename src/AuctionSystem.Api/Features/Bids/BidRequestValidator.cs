using FluentValidation;

namespace AuctionSystem.Api.Features.Bids;

public class BidRequestValidator : AbstractValidator<BidRequest>
{
    public BidRequestValidator()
    {
        RuleFor(b => b.AuctionId)
            .NotEmpty();
        RuleFor(b => b.Body.Amount)
            .GreaterThan(0)
            .PrecisionScale(12, 2, false);
        RuleFor(b => b.IdempotencyKey)
            .NotEmpty()
            .Must(i =>
                Guid.TryParse(i, out var guid) && guid != Guid.Empty);

    }
}