using System.Linq.Expressions;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;

namespace DonationHub.Application.Features.Campaigns;

public sealed record CampaignListItemResponse(
    Guid Id,
    string Title,
    string Description,
    decimal GoalAmount,
    decimal RaisedAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    CampaignStatus Status)
{
    internal static Expression<Func<Campaign, CampaignListItemResponse>> Project(
        CampaignLanguage language)
    {
        var useArabic = language == CampaignLanguage.Arabic;

        return campaign => new CampaignListItemResponse(
            campaign.Id,
            useArabic ? campaign.TitleAr : campaign.TitleEn,
            useArabic ? campaign.DescriptionAr : campaign.DescriptionEn,
            campaign.GoalAmount,
            campaign.RaisedAmount,
            DateTime.SpecifyKind(campaign.EndDate, DateTimeKind.Utc),
            campaign.CategoryId,
            campaign.BannerFileName,
            campaign.Status);
    }
}
