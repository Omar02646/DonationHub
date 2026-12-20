using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Create
{
    public sealed record CreateCampaignCommand(
        string TitleAr,
        string TitleEn,
        string DescriptionAr,
        string DescriptionEn,
        decimal GoalAmount,
        DateTimeOffset EndDate,
        Guid CategoryId,
        Guid CreatedByUserId
    ) : IRequest<Result<Guid>>;
}