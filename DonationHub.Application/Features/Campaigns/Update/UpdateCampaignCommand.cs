using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Update
{
    public sealed record UpdateCampaignCommand(
        Guid Id,
        string TitleAr,
        string TitleEn,
        string DescriptionAr,
        string DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        byte[] RowVersion)
        : IRequest<Result<UpdateCampaignResponse>>;
}