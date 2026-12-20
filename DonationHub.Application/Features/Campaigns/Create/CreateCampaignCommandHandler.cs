using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Formats.Asn1;

namespace DonationHub.Application.Features.Campaigns.Create
{
    public sealed class CreateCampaignCommandHandler
        : IRequestHandler<CreateCampaignCommand, Result<Guid>>
    {
        private readonly IGenericRepository<Category, Guid>
            _categoryRepository;

        private readonly IGenericRepository<Campaign, Guid>
            _campaignRepository;

        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        private readonly IDatabaseErrorClassifier
        _databaseErrorClassifier;

        public CreateCampaignCommandHandler(
            IGenericRepository<Category, Guid> categoryRepository,
            IGenericRepository<Campaign, Guid> campaignRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider,
             IDatabaseErrorClassifier databaseErrorClassifier)
        {
            _categoryRepository = categoryRepository;
            _campaignRepository = campaignRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _databaseErrorClassifier = databaseErrorClassifier;
        }

        public async Task<Result<Guid>> Handle(
            CreateCampaignCommand request,
            CancellationToken cancellationToken)
        {
            // 1. Get Category by Id
            var category = await _categoryRepository
                .GetByIdAsync(request.CategoryId,cancellationToken);

            // 2. If Category doesn't exist,
            //    return Errors.Category.NotFound
            if (category is null)
            {

                return Result<Guid>.Failure(Errors.Category.NotFound);



            }

            // 3. Get current UTC time using TimeProvider

            var currentUtc =  _timeProvider.GetUtcNow().UtcDateTime;

            // 4. Call Campaign.Create()

            var campaignResult = Campaign.Create(
                request.TitleAr,
                request.TitleEn,
                request.DescriptionAr,
                request.DescriptionEn,
                request.GoalAmount,
                request.EndDate.UtcDateTime,
                category.Id,
                request.CreatedByUserId,
                currentUtc
                );

            // 5. If creation fails,
            //    return the original domain error

            if (campaignResult.IsFailure)
            {
                return Result<Guid>.Failure(campaignResult.Error!);
            }

            // 6. Extract the Campaign entity
            //    from the successful result

            var campaign = campaignResult.Value;

            try
            {
                await _campaignRepository.AddAsync(
                    campaign,
                    cancellationToken);

                await _unitOfWork.CompleteAsync(
                    cancellationToken);
            }
            catch (DbUpdateException ex)
                when (_databaseErrorClassifier
                    .IsCampaignCategoryForeignKeyViolation(ex))
            {
                return Result<Guid>.Failure(
                    Errors.Category.NotFound);
            }

            return Result<Guid>.Success(campaign.Id);
        }
    }
}