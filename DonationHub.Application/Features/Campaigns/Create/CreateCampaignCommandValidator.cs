using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.Create
{
    public sealed class CreateCampaignCommandValidator
        : AbstractValidator<CreateCampaignCommand>
    {
        public CreateCampaignCommandValidator()
        {
            RuleFor(x => x.TitleAr)
                .NotEmpty();

            RuleFor(x => x.TitleEn)
                .NotEmpty();

            RuleFor(x => x.DescriptionAr)
                .NotEmpty();

            RuleFor(x => x.DescriptionEn)
                .NotEmpty();

            RuleFor(x => x.GoalAmount)
                .GreaterThan(0m)
                .PrecisionScale(18, 2, true);

            RuleFor(x => x.EndDate)
                .NotEmpty();

            RuleFor(x => x.CategoryId)
                .NotEmpty();

            RuleFor(x => x.CreatedByUserId)
                .NotEmpty();
        }
    }
}