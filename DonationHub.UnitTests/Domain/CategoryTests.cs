using DonationHub.Domain.Common;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class CategoryTests
{
    [Fact]
    public void EnsureCanBeDeleted_WithCampaigns_ReturnsHasCampaigns()
    {
        var category = CampaignData.NewCategory();

        var result = category.EnsureCanBeDeleted(hasCampaigns: true);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Category.HasCampaigns);
    }

    [Fact]
    public void EnsureCanBeDeleted_WithoutCampaigns_AllowsDeletion()
    {
        var category = CampaignData.NewCategory();

        var result = category.EnsureCanBeDeleted(hasCampaigns: false);

        result.IsSuccess.Should().BeTrue();
    }
}
