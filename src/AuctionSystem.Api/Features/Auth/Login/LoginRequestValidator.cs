using AuctionSystem.Api.Features.Auth.Login;
using FluentValidation;

namespace AuctionSystem.Api.Features.Auth;

public class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(l => l.Email)
            .NotEmpty()
            .MaximumLength(256)
            .EmailAddress();
        RuleFor(l => l.Password)
            .NotEmpty()
            .MaximumLength(128);
    }
}