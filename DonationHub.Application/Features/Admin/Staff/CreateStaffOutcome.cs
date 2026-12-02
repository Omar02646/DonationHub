
namespace DonationHub.Application.Features.Admin.Staff
{
    public record CreateStaffOutcome(
        bool Succeeded,
        string? ErrorCode = null,
        IReadOnlyList<string>? Errors = null,
        Guid? UserId = null
    );
}
