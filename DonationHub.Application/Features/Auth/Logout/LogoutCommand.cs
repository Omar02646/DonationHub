using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Logout
{
    public record LogoutCommand(
        Guid UserId,
        string RefreshToken
    ) : IRequest<Result>;
}