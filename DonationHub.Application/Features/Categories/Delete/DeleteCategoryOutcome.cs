
namespace DonationHub.Application.Features.Categories.Delete
{
    public record DeleteCategoryOutcome(
        bool Succeeded,
        string? ErrorCode = null);
}
