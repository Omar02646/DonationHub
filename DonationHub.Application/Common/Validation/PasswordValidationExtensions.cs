using FluentValidation;

namespace DonationHub.Application.Common.Validation
{
    public static class PasswordValidationExtensions
    {
        public static IRuleBuilderOptions<T, string>
            ValidPassword<T>(
                this IRuleBuilder<T, string> ruleBuilder)
        {
            return ruleBuilder
                .NotEmpty()
                .MinimumLength(8)
                .Matches("[A-Z]")
                .WithMessage("Password must contain an uppercase letter.")
                .Matches("[a-z]")
                .WithMessage("Password must contain a lowercase letter.")
                .Matches("[0-9]")
                .WithMessage("Password must contain a digit.");
        }
    }
}