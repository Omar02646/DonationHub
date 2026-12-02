
namespace DonationHub.Application.Features.Auth.Register
{
    public record RegisterOutcome(
        bool Succeeded,
        string? ErrorCode = null,
        IReadOnlyList<string>? Errors = null);
}
