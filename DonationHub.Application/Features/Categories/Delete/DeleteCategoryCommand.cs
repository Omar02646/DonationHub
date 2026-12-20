using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Categories.Delete
{
    public record DeleteCategoryCommand(Guid Id)
        : IRequest<Result>;
}