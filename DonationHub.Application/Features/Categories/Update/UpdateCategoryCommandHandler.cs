
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.Update
{
    public class UpdateCategoryCommandHandler
        : IRequestHandler<UpdateCategoryCommand, Result>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IGenericRepository<Category, Guid> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;
        private readonly IDatabaseErrorClassifier _databaseErrorClassifier;

        public UpdateCategoryCommandHandler(
            IApplicationDbContext dbContext,
            IGenericRepository<Category, Guid> categoryRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider,
            IDatabaseErrorClassifier databaseErrorClassifier)
        {
            _dbContext = dbContext;
            _categoryRepository = categoryRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
            _databaseErrorClassifier = databaseErrorClassifier;
        }

        public async Task<Result> Handle(
            UpdateCategoryCommand request,
            CancellationToken cancellationToken)
        {
            
            var categoryToUpdate = await _categoryRepository.GetByIdAsync(request.Id, cancellationToken);

            
            if (categoryToUpdate is null)
            {
                return Result.Failure(Errors.Category.NotFound);
            }


            var nameAr = request.NameAr.Trim();
            var nameEn = request.NameEn.Trim();


         
            var categoryAlreadyExists = await _dbContext.Categories
              .AnyAsync(c =>
                  c.Id !=request.Id  &&
                  (c.NameAr == nameAr || c.NameEn == nameEn),cancellationToken);
         

            if (categoryAlreadyExists)
            {
                return Result.Failure(Errors.Category.NameAlreadyExists);
            }

          
            try
            {
                categoryToUpdate.UpdateDetails(
                    nameAr,
                    nameEn,
                    request.DescriptionAr,
                    request.DescriptionEn,
                    _timeProvider.GetUtcNow().UtcDateTime);

                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
               when (_databaseErrorClassifier
                   .IsUniqueConstraintViolation(ex))
            {
                return Result.Failure(Errors.Category.NameAlreadyExists);
            }

            

            return Result.Success();
        }
    }
}
