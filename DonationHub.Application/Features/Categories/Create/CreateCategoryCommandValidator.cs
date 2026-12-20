using FluentValidation;

namespace DonationHub.Application.Features.Categories.Create
{
    public class CreateCategoryCommandValidator
        : AbstractValidator<CreateCategoryCommand>
    {
        public CreateCategoryCommandValidator()
        {
            RuleFor(c => c.NameAr)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c => c.NameEn)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}