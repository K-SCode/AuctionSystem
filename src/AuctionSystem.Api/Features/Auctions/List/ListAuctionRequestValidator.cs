using FluentValidation;

namespace AuctionSystem.Api.Features.Auctions.List;

public class ListAuctionRequestValidator : AbstractValidator<ListAuctionRequest>
{
    public ListAuctionRequestValidator()
    {
        RuleFor(a => a.Cursor)
            .Must(c => Cursor.TryDecode(c, out _))
            .When(a => a.Cursor is not null);
        RuleFor(a => a.Limit)
            .InclusiveBetween(1, 100);
        RuleFor(a => a.Status)
            .IsInEnum();
    }
}