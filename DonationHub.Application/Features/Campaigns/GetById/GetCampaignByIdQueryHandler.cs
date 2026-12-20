using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetById;

public sealed class GetCampaignByIdQueryHandler(
    IApplicationDbContext dbContext,
    TimeProvider timeProvider)
    : IRequestHandler<GetCampaignByIdQuery, Result<CampaignDetailsResponse>>
{
    public async Task<Result<CampaignDetailsResponse>> Handle(
        GetCampaignByIdQuery request,
        CancellationToken cancellationToken)
    {
        var useArabic = request.Language == CampaignLanguage.Arabic;
        var campaign = await dbContext.Campaigns
            .AsNoTracking()
            .Where(campaign => campaign.Id == request.Id)
            .Select(campaign => new CampaignDetailsResponse(
                campaign.Id,
                useArabic ? campaign.TitleAr : campaign.TitleEn,
                useArabic ? campaign.DescriptionAr : campaign.DescriptionEn,
                campaign.GoalAmount,
                campaign.RaisedAmount,
                DateTime.SpecifyKind(campaign.EndDate, DateTimeKind.Utc),
                campaign.CategoryId,
                campaign.BannerFileName,
                campaign.Status,
                campaign.CreatedByUserId,
                DateTime.SpecifyKind(campaign.CreatedAt, DateTimeKind.Utc),
                DateTime.SpecifyKind(campaign.UpdatedAt, DateTimeKind.Utc),
                campaign.IsDeleted,
                campaign.RowVersion))
            .SingleOrDefaultAsync(cancellationToken);

        if (campaign is null)
        {
            return Result<CampaignDetailsResponse>.Failure(Errors.Campaign.NotFound);
        }

        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        return Result<CampaignDetailsResponse>.Success(campaign with
        {
            ProgressPercent = CampaignMetrics.ProgressPercent(campaign.RaisedAmount, campaign.GoalAmount),
            DaysLeft = CampaignMetrics.DaysLeft(campaign.EndDate, nowUtc)
        });
    }
}
