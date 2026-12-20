using FluentValidation;

namespace DonationHub.Application.Features.Categories.Update
{
    public class UpdateCategoryCommandValidator
        : AbstractValidator<UpdateCategoryCommand>
    {
        public UpdateCategoryCommandValidator()
        {
            RuleFor(c => c.Id)
                .NotEmpty();

            RuleFor(c => c.NameAr)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(c => c.NameEn)
                .NotEmpty()
                .MaximumLength(100);
        }
    }
}