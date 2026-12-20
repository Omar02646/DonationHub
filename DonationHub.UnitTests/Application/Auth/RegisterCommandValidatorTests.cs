using DonationHub.Application.Features.Auth.Register;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application.Auth;

public class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    // Synthetic eight-character input at the policy boundary.
    private readonly RegisterCommand _valid =
        new("reader@example.test", "Test Reader", "Abcdefg1", "en");

    [Theory]
    [InlineData("Abcdef1")]  // Seven characters
    [InlineData("abcdefg1")] // No uppercase
    [InlineData("ABCDEFG1")] // No lowercase
    [InlineData("Abcdefgh")] // No digit
    public void PasswordViolatingOnePolicyRule_RejectsOnlyPassword(string input)
    {
        var command = _valid with { Password = input };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Password).Only();
    }

    [Fact]
    public void EightCharactersMeetingAllRules_PassesValidation()
    {
        var result = _validator.TestValidate(_valid);

        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void ExplicitEmptyLanguage_RejectsOnlyPreferredLanguage()
    {
        var command = _valid with { PreferredLanguage = "" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.PreferredLanguage).Only();
    }

    [Fact]
    public void EmailLongerThanStorageLimit_RejectsOnlyEmail()
    {
        var command = _valid with { Email = new string('a', 244) + "@example.test" };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.Email).WithErrorCode("MaximumLengthValidator").Only();
    }
}
