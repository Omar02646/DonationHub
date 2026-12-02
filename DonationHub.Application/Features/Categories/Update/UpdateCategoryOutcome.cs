
namespace DonationHub.Application.Features.Categories.Update
{
    public record UpdateCategoryOutcome(
        bool Succeeded,
        string? ErrorCode = null);
}
