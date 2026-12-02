
namespace DonationHub.Application.Features.Auth.Logout
{
    public record LogoutOutcome(
        bool Succeeded,
        string? ErrorCode = null
    );
}
