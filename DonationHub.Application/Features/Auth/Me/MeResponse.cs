
namespace DonationHub.Application.Features.Auth.Me
{
    public record MeResponse(
        Guid UserId,
        string Email,
        string FullName,
        string PreferredLanguage,
        IReadOnlyList<string> Roles
    );
}
