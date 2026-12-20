using DonationHub.Application.Common.Validation;
using FluentValidation;

namespace DonationHub.Application.Features.Admin.Staff
{
    public class CreateStaffCommandValidator
        : AbstractValidator<CreateStaffCommand>
    {
        public CreateStaffCommandValidator()
        {
            RuleFor(c => c.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(256);

            RuleFor(c => c.FullName)
                .NotEmpty();

            RuleFor(c => c.TemporaryPassword)
                .ValidPassword();

            RuleFor(c => c.PreferredLanguage)
                .Must(language => language is "en" or "ar")
                .WithMessage("Preferred language must be 'en' or 'ar'.");

            RuleFor(c => c.Role)
                .Must(role => role is "Admin" or "CampaignManager")
                .WithMessage("Role must be Admin or CampaignManager.");
        }
    }
}