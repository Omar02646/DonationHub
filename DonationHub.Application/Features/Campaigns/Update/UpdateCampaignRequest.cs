namespace DonationHub.Application.Features.Campaigns.Update
{
    public sealed record UpdateCampaignRequest(
        string TitleAr,
        string TitleEn,
        string DescriptionAr,
        string DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        byte[] RowVersion);
}