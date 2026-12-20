using DonationHub.Application.Features.Campaigns;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;

namespace DonationHub.UnitTests.Application.Campaigns;

public class CampaignListItemResponseTests
{
    [Theory]
    [InlineData(CampaignLanguage.Arabic, "كتب", "كتب للطلاب")]
    [InlineData(CampaignLanguage.English, "Books", "Books for students")]
    public void Project_SelectsBothFieldsInRequestedLanguage(
        CampaignLanguage language, string title, string description)
    {
        var campaign = CampaignData.ActiveCampaign();
        var project = CampaignListItemResponse.Project(language).Compile();

        var response = project(campaign);

        response.Title.Should().Be(title);
        response.Description.Should().Be(description);
    }
}
