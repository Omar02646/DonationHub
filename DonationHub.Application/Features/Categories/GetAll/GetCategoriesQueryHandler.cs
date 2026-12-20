
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Features.Categories.GetAll
{
    public class GetCategoriesQueryHandler
        : IRequestHandler<GetCategoriesQuery,
            Result<IReadOnlyList<CategoryResponse>>>
    {
        private readonly IApplicationDbContext _dbContext;

        public GetCategoriesQueryHandler(
            IApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Result<IReadOnlyList<CategoryResponse>>> Handle(
            GetCategoriesQuery request,
            CancellationToken cancellationToken)
        {
            var categories = await _dbContext.Categories
                .AsNoTracking()
                .Select(c => new CategoryResponse(
                    c.Id,
                    c.NameAr,
                    c.NameEn,
                    c.DescriptionAr,
                    c.DescriptionEn))
                .ToListAsync(cancellationToken);

            return Result<IReadOnlyList<CategoryResponse>>
                .Success(categories);
        }
    }
}
