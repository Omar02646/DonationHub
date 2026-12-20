using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.Update
{
    public sealed class UpdateCampaignCommandValidator
        : AbstractValidator<UpdateCampaignCommand>
    {
        public UpdateCampaignCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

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

            RuleFor(x => x.RowVersion)
                .Must(rowVersion =>
                    rowVersion is not null &&
                    rowVersion.Length == 8)
                .WithMessage(
                    "RowVersion must contain exactly 8 bytes.");
        }
    }
}