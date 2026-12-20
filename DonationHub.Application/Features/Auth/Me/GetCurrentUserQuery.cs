using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Me
{
    public record GetCurrentUserQuery(
        Guid UserId
    ) : IRequest<Result<MeResponse>>;
}