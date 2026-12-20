
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetById
{
    public class GetCategoryByIdQueryHandler
        : IRequestHandler<GetCategoryByIdQuery,
            Result<CategoryResponse>>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetCategoryByIdQueryHandler(
            IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<CategoryResponse>> Handle(
            GetCategoryByIdQuery request,
            CancellationToken cancellationToken)
        {
            // 1. Find category by request.Id

            var category = await _dbContext.Categories
            .AsNoTracking()
            .Where(c => c.Id == request.Id)
            .Select(c => new CategoryResponse(
                c.Id,
                c.NameAr,
                c.NameEn,
                c.DescriptionAr,
                c.DescriptionEn))
            .FirstOrDefaultAsync(cancellationToken);




            if (category is null)
            {


                return
                    Result<CategoryResponse>.Failure(Errors.Category.NotFound);

            }

            return

                Result<CategoryResponse>.Success(category);



        }
    }
}
