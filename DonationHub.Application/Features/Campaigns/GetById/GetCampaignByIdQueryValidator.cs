using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetById;

public sealed class GetCampaignByIdQueryValidator : AbstractValidator<GetCampaignByIdQuery>
{
    public GetCampaignByIdQueryValidator()
    {
        RuleFor(query => query.Id).NotEmpty();
        RuleFor(query => query.Language).IsInEnum();
    }
}
