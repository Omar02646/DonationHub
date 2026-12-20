using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.GetSuccessStories;

public sealed class GetSuccessStoriesQueryHandler(IApplicationDbContext dbContext)
    : IRequestHandler<GetSuccessStoriesQuery, Result<IReadOnlyList<CampaignListItemResponse>>>
{
    public async Task<Result<IReadOnlyList<CampaignListItemResponse>>> Handle(
        GetSuccessStoriesQuery request,
        CancellationToken cancellationToken)
    {
        var campaigns = await dbContext.Campaigns
            .AsNoTracking()
            .Where(campaign => campaign.Status == CampaignStatus.Completed)
            .Select(CampaignListItemResponse.Project(request.Language))
            .ToListAsync(cancellationToken);

        return Result<IReadOnlyList<CampaignListItemResponse>>.Success(campaigns);
    }
}
