using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Categories.Create
{
    public record CreateCategoryCommand(
        string NameAr,
        string NameEn,
        string? DescriptionAr,
        string? DescriptionEn
    ) : IRequest<Result<Guid>>;
}