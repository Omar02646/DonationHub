using FluentValidation;

namespace DonationHub.Application.Features.Auth.Logout
{
    public class LogoutCommandValidator
        : AbstractValidator<LogoutCommand>
    {
        public LogoutCommandValidator()
        {
            RuleFor(c => c.UserId)
                .NotEmpty();

            RuleFor(c => c.RefreshToken)
                .NotEmpty();
        }
    }
}