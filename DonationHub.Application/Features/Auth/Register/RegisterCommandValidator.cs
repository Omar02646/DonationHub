using DonationHub.Application.Common.Validation;
using FluentValidation;

namespace DonationHub.Application.Features.Auth.Register
{
    public class RegisterCommandValidator
        : AbstractValidator<RegisterCommand>
    {
        public RegisterCommandValidator()
        {
            RuleFor(c => c.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(c => c.FullName)
                .NotEmpty();

            RuleFor(c => c.Password)
                .ValidPassword();

            RuleFor(c => c.PreferredLanguage)
                .Must(language => language is "en" or "ar")
                .WithMessage("Preferred language must be 'en' or 'ar'.");
        }
    }
}