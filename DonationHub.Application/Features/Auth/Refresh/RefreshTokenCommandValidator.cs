using FluentValidation;

namespace DonationHub.Application.Features.Auth.Refresh
{
    public class RefreshTokenCommandValidator
        : AbstractValidator<RefreshTokenCommand>
    {
        public RefreshTokenCommandValidator()
        {
            RuleFor(c => c.RefreshToken)
                .NotEmpty();
        }
    }
}