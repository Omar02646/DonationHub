using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Login
{
    public record LoginCommand(
        string Email,
        string Password
    ) : IRequest<Result<LoginResponse>>;
}