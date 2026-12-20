using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class DonationTests
{
    [Fact]
    public void NewDonation_AtCampaignDeadline_IsRejectedEvenBeforeExpiryIsRecorded()
    {
        var campaign = CampaignData.ActiveCampaign();

        Action donate = () => new Donation(campaign, Guid.NewGuid(), 25m,
            campaign.EndDate, minAmount: 1m, maxAmount: 10_000m);

        donate.Should().Throw<InvalidOperationException>();
        campaign.RaisedAmount.Should().Be(0m);
    }

    [Theory]
    [InlineData(4)]
    [InlineData(51)]
    public void NewDonation_OutsideConfiguredLimits_RejectsAmount(int amount)
    {
        var campaign = CampaignData.ActiveCampaign();

        Action donate = () => new Donation(campaign, Guid.NewGuid(), amount,
            CampaignData.Utc, minAmount: 5m, maxAmount: 50m);

        donate.Should().Throw<ArgumentException>().WithParameterName("amount");
    }

    [Fact]
    public void FailedDonation_CannotSucceedOrIncreaseFunds()
    {
        var campaign = CampaignData.ActiveCampaign();
        var donation = CampaignData.PendingDonation(campaign, 25m);
        donation.MarkAsFailed("Declined");

        Action record = () => campaign.RecordSuccessfulDonation(donation, CampaignData.Utc, "R-1");

        record.Should().Throw<InvalidOperationException>();
        donation.Status.Should().Be(DonationStatus.Failed);
        campaign.RaisedAmount.Should().Be(0m);
    }
}
