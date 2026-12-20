using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Campaigns.Delete;

public sealed record DeleteCampaignCommand(Guid Id) : IRequest<Result>;
