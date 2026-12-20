using DonationHub.Domain.Enums;

namespace DonationHub.Application.Features.Campaigns.GetById;

public sealed record CampaignDetailsResponse(
    Guid Id,
    string Title,
    string Description,
    decimal GoalAmount,
    decimal RaisedAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    CampaignStatus Status,
    Guid CreatedByUserId,
    DateTime CreatedAt,
    DateTime UpdatedAt,
    bool IsDeleted,
    byte[] RowVersion)
{
    public decimal ProgressPercent { get; init; }
    public int DaysLeft { get; init; }
}
