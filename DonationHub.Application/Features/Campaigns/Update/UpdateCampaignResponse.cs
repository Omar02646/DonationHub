namespace DonationHub.Application.Features.Campaigns.Update
{
    public sealed record UpdateCampaignResponse(
        Guid Id,
        string TitleAr,
        string TitleEn,
        string DescriptionAr,
        string DescriptionEn,
        decimal GoalAmount,
        DateTime EndDate,
        Guid CategoryId,
        byte[] RowVersion);
}