using DonationHub.Application.Features.Campaigns.Create;
using DonationHub.UnitTests.Fixtures;
using FluentValidation.TestHelper;

namespace DonationHub.UnitTests.Application.Campaigns;

public class CreateCampaignCommandValidatorTests
{
    private readonly CreateCampaignCommandValidator _validator = new();
    private readonly CreateCampaignCommand _valid = CampaignData.NewCommand(Guid.NewGuid());

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingArabicTitle_RejectsOnlyTitleAr(string? title)
    {
        var command = _valid with { TitleAr = title! };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.TitleAr).Only();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void MissingEnglishTitle_RejectsOnlyTitleEn(string? title)
    {
        var command = _valid with { TitleEn = title! };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.TitleEn).Only();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void NonPositiveGoal_RejectsOnlyGoalAmount(int goal)
    {
        var command = _valid with { GoalAmount = goal };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.GoalAmount).Only();
    }

    [Fact]
    public void EmptyCategory_RejectsOnlyCategoryId()
    {
        var command = _valid with { CategoryId = Guid.Empty };

        var result = _validator.TestValidate(command);

        result.ShouldHaveValidationErrorFor(c => c.CategoryId).Only();
    }

    [Fact]
    public void ValidBilingualCommand_PassesValidation()
    {
        var result = _validator.TestValidate(_valid);

        result.ShouldNotHaveAnyValidationErrors();
    }
}
