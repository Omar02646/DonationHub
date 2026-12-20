using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Campaigns.Update
{
    public sealed class UpdateCampaignCommandHandler
        : IRequestHandler<UpdateCampaignCommand,
            Result<UpdateCampaignResponse>>
    {
        private readonly IGenericRepository<Campaign, Guid>
            _campaignRepository;

        private readonly IGenericRepository<Category, Guid>
            _categoryRepository;

        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        private readonly IDatabaseErrorClassifier
            _databaseErrorClassifier;

        public UpdateCampaignCommandHandler(
            IGenericRepository<Campaign, Guid> campaignRepository,
            IGenericRepository<Category, Guid> categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider,
            IDatabaseErrorClassifier databaseErrorClassifier)
        {
            _campaignRepository = campaignRepository;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _databaseErrorClassifier = databaseErrorClassifier;
        }

        public async Task<Result<UpdateCampaignResponse>> Handle(
            UpdateCampaignCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Load the tracked campaign

            var campaign = await _campaignRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (campaign is null)
            {
                return Result<UpdateCampaignResponse>.Failure(
                    Errors.Campaign.NotFound);
            }

            // 2. Check the client RowVersion

            if (!campaign.RowVersion.SequenceEqual(
                    request.RowVersion))
            {
                return Result<UpdateCampaignResponse>.Failure(
                    Errors.Campaign.ConcurrencyConflict);
            }

            // 3. Check category existence if changed

            if (campaign.CategoryId != request.CategoryId)
            {
                var category = await _categoryRepository
                    .GetByIdAsync(
                        request.CategoryId,
                        cancellationToken);

                if (category is null)
                {
                    return Result<UpdateCampaignResponse>.Failure(
                        Errors.Category.NotFound);
                }
            }

            // 4. Get current UTC time

            var nowUtc = _timeProvider
                .GetUtcNow().UtcDateTime;

            // 5. Apply domain rules and update the entity

            var updateResult = campaign.UpdateDetails(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.GoalAmount,
                request.EndDate.UtcDateTime,
                request.CategoryId,
                nowUtc);

            if (updateResult.IsFailure)
            {
                return Result<UpdateCampaignResponse>.Failure(
                    updateResult.Error!);
            }

            // 6. Save changes

            _campaignRepository.SetOriginalValue(
                campaign, c => c.RowVersion, request.RowVersion);

            try
            {
                await _unitOfWork.CompleteAsync(
                    cancellationToken);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Result<UpdateCampaignResponse>.Failure(
                    Errors.Campaign.ConcurrencyConflict);
            }
            catch (DbUpdateException ex)
                when (_databaseErrorClassifier
                    .IsCampaignCategoryForeignKeyViolation(ex))
            {
                return Result<UpdateCampaignResponse>.Failure(
                    Errors.Category.NotFound);
            }

            // 7. Create response after successful persistence

            var response = new UpdateCampaignResponse(
                campaign.Id,
                campaign.TitleAr,
                campaign.TitleEn,
                campaign.DescriptionAr,
                campaign.DescriptionEn,
                campaign.GoalAmount,
                campaign.EndDate,
                campaign.CategoryId,
                campaign.RowVersion);

            return Result<UpdateCampaignResponse>.Success(
                response);
        }
    }
}
