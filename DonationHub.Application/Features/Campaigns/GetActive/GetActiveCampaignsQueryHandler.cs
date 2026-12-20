using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetActive;

public sealed class GetActiveCampaignsQueryHandler(
    IApplicationDbContext dbContext,
    TimeProvider timeProvider)
    : IRequestHandler<GetActiveCampaignsQuery, Result<IReadOnlyList<CampaignListItemResponse>>>
{
    public async Task<Result<IReadOnlyList<CampaignListItemResponse>>> Handle(
        GetActiveCampaignsQuery request,
        CancellationToken cancellationToken)
    {
        var nowUtc = timeProvider.GetUtcNow().UtcDateTime;
        var campaigns = await dbContext.Campaigns
            .AsNoTracking()
            .Where(campaign => campaign.Status == CampaignStatus.Active && campaign.EndDate > nowUtc)
            .Select(CampaignListItemResponse.Project(request.Language))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CampaignListItemResponse>>.Success(campaigns);
    }
}
