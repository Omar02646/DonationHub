using DonationHub.Application.Features.Campaigns.Create;
using DonationHub.Domain.Entities;
using Moq;

namespace DonationHub.UnitTests.Fixtures;

internal static class CampaignData
{
    public static readonly DateTimeOffset Now = new(2026, 5, 10, 12, 0, 0, TimeSpan.Zero);
    public static DateTime Utc => Now.UtcDateTime;

    public static Mock<TimeProvider> Clock()
    {
        var clock = new Mock<TimeProvider>(MockBehavior.Strict);
        clock.Setup(provider => provider.GetUtcNow()).Returns(Now);
        return clock;
    }

    public static Category NewCategory() =>
        new("تعليم", "Education", null, null, Utc);

    public static CreateCampaignCommand NewCommand(Guid categoryId) =>
        new("كتب", "Books", "كتب للطلاب", "Books for students",
            100m, Now.AddDays(10), categoryId, Guid.NewGuid());

    public static Campaign ActiveCampaign() =>
        Campaign.Create("كتب", "Books", "كتب للطلاب", "Books for students",
            100m, Utc.AddDays(10), Guid.NewGuid(), Guid.NewGuid(), Utc).Value;

    public static Donation PendingDonation(Campaign campaign, decimal amount) =>
        new(campaign, Guid.NewGuid(), amount, Utc, minAmount: 1m, maxAmount: 10_000m);
}
