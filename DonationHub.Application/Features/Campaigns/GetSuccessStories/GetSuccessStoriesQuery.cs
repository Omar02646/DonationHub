using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetSuccessStories;

public sealed record GetSuccessStoriesQuery(CampaignLanguage Language)
    : IRequest<Result<IReadOnlyList<CampaignListItemResponse>>>;
