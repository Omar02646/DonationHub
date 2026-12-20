namespace DonationHub.Application.Common.Models
{
    public record IdentityUserInfo(
        Guid Id,
        string Email,
        bool IsActive,
        IReadOnlyList<string> Roles,
        string FullName,
        string PreferredLanguage);
}