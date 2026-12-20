
using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Categories.GetAll
{
    public record GetCategoriesQuery
        : IRequest<Result<IReadOnlyList<CategoryResponse>>>;
}
