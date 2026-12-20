namespace DonationHub.Application.Features.Campaigns.GetById;

internal static class CampaignMetrics
{
    internal static decimal ProgressPercent(decimal raisedAmount, decimal goalAmount) =>
        raisedAmount >= goalAmount ? 100m : raisedAmount / goalAmount * 100m;

    internal static int DaysLeft(DateTime endDate, DateTime nowUtc)
    {
        if (endDate <= nowUtc)
        {
            return 0;
        }

        // A partial remaining day counts as one day, including a single tick.
        var remaining = endDate - nowUtc;
        return remaining.Days + (remaining.Ticks % TimeSpan.TicksPerDay == 0 ? 0 : 1);
    }
}
