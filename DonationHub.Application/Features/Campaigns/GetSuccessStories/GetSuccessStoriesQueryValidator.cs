using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.GetSuccessStories;

public sealed class GetSuccessStoriesQueryValidator : AbstractValidator<GetSuccessStoriesQuery>
{
    public GetSuccessStoriesQueryValidator()
    {
        RuleFor(query => query.Language).IsInEnum();
    }
}
