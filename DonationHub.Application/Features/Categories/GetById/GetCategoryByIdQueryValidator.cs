using FluentValidation;

namespace DonationHub.Application.Features.Categories.GetById
{
    public class GetCategoryByIdQueryValidator
        : AbstractValidator<GetCategoryByIdQuery>
    {
        public GetCategoryByIdQueryValidator()
        {
            RuleFor(q => q.Id)
                .NotEmpty();
        }
    }
}