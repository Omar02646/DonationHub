using FluentValidation;

namespace DonationHub.Application.Features.Categories.Delete
{
    public class DeleteCategoryCommandValidator
        : AbstractValidator<DeleteCategoryCommand>
    {
        public DeleteCategoryCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty();
        }
    }
}