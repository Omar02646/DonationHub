using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Register
{
    public record RegisterCommand(
        string Email,
        string FullName,
        string Password,
        string PreferredLanguage
    ) : IRequest<Result>;
}