
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.Create
{
    public class CreateCategoryCommandHandler
        : IRequestHandler<CreateCategoryCommand, Result<Guid>>
    {
        private readonly IApplicationDbContext _dbContext;
        private readonly IGenericRepository<Category, Guid> _categoryRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        private readonly IDatabaseErrorClassifier _databaseErrorClassifier;

        public CreateCategoryCommandHandler(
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

        public async Task<Result<Guid>> Handle(
            CreateCategoryCommand request,
            CancellationToken cancellationToken)
        {
         
            var nameAr = request.NameAr.Trim();
            var nameEn = request.NameEn.Trim();


    

            var nameAlreadyExists = await _dbContext
               .Categories
               .AnyAsync(c =>
                   c.NameAr == nameAr ||
                   c.NameEn == nameEn,cancellationToken);
       
            if (nameAlreadyExists)
            {
                return Result<Guid>
                    .Failure(Errors.Category.NameAlreadyExists);
                    
            }


      
            var category = new Category(
                nameAr,
                nameEn,
                request.DescriptionAr,
                request.DescriptionEn,
                _timeProvider.GetUtcNow().UtcDateTime
            );

            try
            {
                await _categoryRepository.AddAsync(category,cancellationToken);

                await _unitOfWork.CompleteAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
                when (_databaseErrorClassifier
                    .IsUniqueConstraintViolation(ex))
            {
                return Result<Guid>.Failure(
                    Errors.Category.NameAlreadyExists);
            }

            return Result<Guid>.Success(category.Id);



           


          
        }
    }
}
