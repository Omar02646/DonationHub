using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetActive;

public sealed class GetActiveCampaignsQueryValidator : AbstractValidator<GetActiveCampaignsQuery>
{
    public GetActiveCampaignsQueryValidator()
    {
        RuleFor(query => query.Language).IsInEnum();
    }
}
