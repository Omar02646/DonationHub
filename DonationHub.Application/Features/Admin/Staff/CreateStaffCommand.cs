using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Admin.Staff
{
    public record CreateStaffCommand(
        string Email,
        string FullName,
        string TemporaryPassword,
        string Role,
        string PreferredLanguage
    ) : IRequest<Result<Guid>>;
}