using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class CampaignTests
{
    [Fact]
    public void Create_PositiveGoal_StartsActiveWithNothingRaised()
    {
        var now = CampaignData.Utc;

        var result = Campaign.Create("كتب", "Books", "كتب للطلاب", "Books for students",
            0.01m, now.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), now);

        result.IsSuccess.Should().BeTrue();
        result.Value.Status.Should().Be(CampaignStatus.Active);
        result.Value.RaisedAmount.Should().Be(0m);
        result.Value.GoalAmount.Should().Be(0.01m);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Create_NonPositiveGoal_RejectsGoalAmount(int goal)
    {
        var now = CampaignData.Utc;

        var result = Campaign.Create("كتب", "Books", "كتب للطلاب", "Books for students",
            goal, now.AddDays(1), Guid.NewGuid(), Guid.NewGuid(), now);

        result.IsFailure.Should().BeTrue();
        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Code.Should().Be("Validation.Failed");
        error.FieldErrors.Keys.Should().Equal(nameof(Campaign.GoalAmount));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Create_EndAtOrBeforeClock_ReturnsEndDateInPast(int ticks)
    {
        var clock = CampaignData.Clock();
        var end = CampaignData.Utc.AddTicks(ticks);

        var result = Campaign.Create("كتب", "Books", "كتب للطلاب", "Books for students",
            100m, end, Guid.NewGuid(), Guid.NewGuid(), clock.Object.GetUtcNow().UtcDateTime);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.EndDateInPast);
    }

    [Fact]
    public void Update_GoalBelowRaised_RejectsAllChanges()
    {
        var campaign = CampaignData.ActiveCampaign();
        var now = CampaignData.Utc.AddHours(1);
        campaign.RecordSuccessfulDonation(CampaignData.PendingDonation(campaign, 60m), now, "R-1");
        var original = new
        {
            campaign.TitleAr, campaign.TitleEn, campaign.DescriptionAr, campaign.DescriptionEn,
            campaign.GoalAmount, campaign.RaisedAmount, campaign.EndDate, campaign.CategoryId,
            campaign.Status, campaign.UpdatedAt
        };

        var result = campaign.UpdateDetails("أقلام", "Pens", "أقلام للطلاب", "Pens for students",
            59.99m, now.AddDays(5), Guid.NewGuid(), now.AddHours(1));

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.GoalBelowRaised);
        campaign.Should().BeEquivalentTo(original);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Update_ChangedEndAtOrBeforeNow_PreservesOriginalDate(int ticks)
    {
        var campaign = CampaignData.ActiveCampaign();
        var originalEnd = campaign.EndDate;
        var now = CampaignData.Utc.AddDays(1);

        var result = campaign.UpdateDetails("أقلام", "Pens", "أقلام للطلاب", "Pens for students",
            150m, now.AddTicks(ticks), campaign.CategoryId, now);

        result.Error.Should().Be(Errors.Campaign.EndDateInPast);
        campaign.EndDate.Should().Be(originalEnd);
        campaign.UpdatedAt.Should().Be(CampaignData.Utc);
    }

    [Theory]
    [InlineData(CampaignStatus.Completed)]
    [InlineData(CampaignStatus.Expired)]
    public void Update_FinalState_ReturnsNotActive(CampaignStatus finalState)
    {
        var campaign = CampaignData.ActiveCampaign();
        if (finalState == CampaignStatus.Completed)
        {
            campaign.RecordSuccessfulDonation(CampaignData.PendingDonation(campaign, 100m),
                CampaignData.Utc, "R-1");
        }
        else
        {
            campaign.ExpireIfNeeded(campaign.EndDate);
        }

        var result = campaign.UpdateDetails("أقلام", "Pens", "أقلام للطلاب", "Pens for students",
            150m, campaign.EndDate.AddDays(1), campaign.CategoryId, campaign.EndDate);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.NotActive);
        campaign.Status.Should().Be(finalState);
        campaign.GoalAmount.Should().Be(100m);
    }

    [Fact]
    public void RecordSuccessfulDonation_OnlyCountsTheAmountWhenItSucceeds()
    {
        var campaign = CampaignData.ActiveCampaign();
        var donation = CampaignData.PendingDonation(campaign, 25.50m);
        campaign.RaisedAmount.Should().Be(0m);

        campaign.RecordSuccessfulDonation(donation, CampaignData.Utc, "R-1");

        donation.Status.Should().Be(DonationStatus.Succeeded);
        campaign.RaisedAmount.Should().Be(25.50m);
        campaign.Status.Should().Be(CampaignStatus.Active);
    }

    [Theory]
    [InlineData(60, 100)]
    [InlineData(65, 105)]
    public void RecordSuccessfulDonation_ReachesOrExceedsGoal_CompletesCampaign(
        int secondAmount, int total)
    {
        var campaign = CampaignData.ActiveCampaign();
        campaign.RecordSuccessfulDonation(CampaignData.PendingDonation(campaign, 40m),
            CampaignData.Utc, "R-1");
        var second = CampaignData.PendingDonation(campaign, secondAmount);

        campaign.RecordSuccessfulDonation(second, CampaignData.Utc.AddMinutes(1), "R-2");

        campaign.RaisedAmount.Should().Be(total);
        campaign.Status.Should().Be(CampaignStatus.Completed);
        campaign.CanAcceptDonation(CampaignData.Utc.AddMinutes(2)).Should().BeFalse();
    }

    [Fact]
    public void RecordSuccessfulDonation_RepeatedSuccess_DoesNotDoubleCount()
    {
        var campaign = CampaignData.ActiveCampaign();
        var donation = CampaignData.PendingDonation(campaign, 60m);
        campaign.RecordSuccessfulDonation(donation, CampaignData.Utc, "R-1");

        Action repeat = () => campaign.RecordSuccessfulDonation(
            donation, CampaignData.Utc.AddMinutes(1), "R-2");

        repeat.Should().Throw<InvalidOperationException>();
        campaign.RaisedAmount.Should().Be(60m);
        campaign.Status.Should().Be(CampaignStatus.Active);
        donation.ReceiptNumber.Should().Be("R-1");
    }

    [Fact]
    public void SoftDelete_FundedCampaign_PreservesFundsAndStopsNewDonations()
    {
        var campaign = CampaignData.ActiveCampaign();
        campaign.RecordSuccessfulDonation(CampaignData.PendingDonation(campaign, 40m),
            CampaignData.Utc, "R-1");
        var deletedAt = CampaignData.Utc.AddHours(2);

        campaign.SoftDelete(deletedAt);

        campaign.IsDeleted.Should().BeTrue();
        campaign.DeletedAtUtc.Should().Be(deletedAt);
        campaign.RaisedAmount.Should().Be(40m);
        campaign.CanAcceptDonation(deletedAt).Should().BeFalse();
    }
}
