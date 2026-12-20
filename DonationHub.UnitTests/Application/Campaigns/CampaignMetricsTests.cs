using DonationHub.Application.Features.Campaigns.GetById;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;

namespace DonationHub.UnitTests.Application.Campaigns;

public class CampaignMetricsTests
{
    [Theory]
    [InlineData(0, 100, 0)]
    [InlineData(25, 100, 25)]
    [InlineData(100, 100, 100)]
    [InlineData(150, 100, 100)]
    public void ProgressPercent_ReportsProgressCappedAtOneHundred(int raised, int goal, int expected)
    {
        var percent = CampaignMetrics.ProgressPercent(raised, goal);

        percent.Should().Be(expected);
    }

    [Fact]
    public void ProgressPercent_FractionalAmounts_PreservesDecimalPrecision()
    {
        var percent = CampaignMetrics.ProgressPercent(12.35m, 80m);

        percent.Should().Be(15.4375m);
    }

    [Theory]
    [InlineData(72, 0, 3)]
    [InlineData(24, 0, 1)]
    [InlineData(24, 1, 2)]
    [InlineData(5, 0, 1)]
    [InlineData(0, 1, 1)]
    [InlineData(0, 0, 0)]
    [InlineData(0, -1, 0)]
    [InlineData(-48, 0, 0)]
    public void DaysLeft_CountsPartialDaysAndStopsAtZero(int hours, int ticks, int expected)
    {
        var clock = CampaignData.Clock();
        var end = CampaignData.Utc.AddHours(hours).AddTicks(ticks);

        var days = CampaignMetrics.DaysLeft(end, clock.Object.GetUtcNow().UtcDateTime);

        days.Should().Be(expected);
    }
}
