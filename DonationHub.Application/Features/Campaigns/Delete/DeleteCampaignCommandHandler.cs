using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.Delete;

public sealed class DeleteCampaignCommandHandler(
    IGenericRepository<Campaign, Guid> repository,
    IUnitOfWork unitOfWork) : IRequestHandler<DeleteCampaignCommand, Result>
{
    public async Task<Result> Handle(
        DeleteCampaignCommand request,
        CancellationToken cancellationToken)
    {
        var campaign = await repository.GetByIdAsync(request.Id, cancellationToken);
        if (campaign is null || campaign.IsDeleted)
        {
            return Result.Failure(Errors.Campaign.NotFound);
        }

        // The save interceptor converts this to a timestamped soft delete.
        repository.Remove(campaign);

        try
        {
            await unitOfWork.CompleteAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            return Result.Failure(Errors.Campaign.ConcurrencyConflict);
        }

        return Result.Success();
    }
}
