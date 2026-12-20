using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetActive;

public sealed record GetActiveCampaignsQuery(CampaignLanguage Language)
    : IRequest<Result<IReadOnlyList<CampaignListItemResponse>>>;
