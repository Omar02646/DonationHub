using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Categories.GetById
{
    public record GetCategoryByIdQuery(Guid Id)
        : IRequest<Result<CategoryResponse>>;
}