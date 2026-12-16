using FluentValidation;

namespace AuctionSystem.Api.Features.Wallets;

public class WalletDepositRequestValidator : AbstractValidator<WalletDepositRequest>
{
    public WalletDepositRequestValidator()
    {
        RuleFor(w => w.Amount)
            .GreaterThan(0)
            .PrecisionScale(12, 2, false);
    }
}