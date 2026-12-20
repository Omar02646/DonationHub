
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.Delete
{
    public class DeleteCategoryCommandHandler
        : IRequestHandler<DeleteCategoryCommand, Result>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IGenericRepository<Category, Guid> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDatabaseErrorClassifier _databaseErrorClassifier;

        public DeleteCategoryCommandHandler(
            IApplicationDbContext dbContext,
            IGenericRepository<Category, Guid> categoryRepository,
            IUnitOfWork unitOfWork,
            IDatabaseErrorClassifier databaseErrorClassifier)
        {
            _dbContext = dbContext;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _databaseErrorClassifier = databaseErrorClassifier;
        }


        public async Task<Result> Handle(
            DeleteCategoryCommand request,
            CancellationToken cancellationToken)
        {
            var category = await _categoryRepository
                .GetByIdAsync(request.Id, cancellationToken);

            if (category is null)
            {
                return Result.Failure(Errors.Category.NotFound);
            }

            var categoryHasCampaigns = await _dbContext.Campaigns
                .IgnoreQueryFilters()
                .AnyAsync(
                    c => c.CategoryId == category.Id,
                    cancellationToken);

            var deletionResult =
                category.EnsureCanBeDeleted(categoryHasCampaigns);

            if (deletionResult.IsFailure)
            {
                return deletionResult;
            }

            try
            {
                _categoryRepository.Remove(category);

                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
                when (_databaseErrorClassifier
                    .IsForeignKeyOrCheckConstraintViolation(ex))
            {
                return Result.Failure(Errors.Category.HasCampaigns);
            }

            return Result.Success();
        }

    }
}
