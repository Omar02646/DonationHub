using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Refresh
{
    public record RefreshTokenCommand(
        string RefreshToken
    ) : IRequest<Result<RefreshResponse>>;
}