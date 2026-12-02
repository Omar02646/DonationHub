
namespace DonationHub.Application.Features.Categories.Create
{
    public record CreateCategoryOutcome(
        bool Succeeded,
        string? ErrorCode = null,
        IReadOnlyList<string>? Errors = null,
        Guid? CategoryId = null
    );
}
