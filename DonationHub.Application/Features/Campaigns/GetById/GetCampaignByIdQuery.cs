using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.GetById;

public sealed record GetCampaignByIdQuery(Guid Id, CampaignLanguage Language)
    : IRequest<Result<CampaignDetailsResponse>>;
