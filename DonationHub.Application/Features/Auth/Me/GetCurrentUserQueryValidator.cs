using FluentValidation;

namespace DonationHub.Application.Features.Auth.Me
{
    public class GetCurrentUserQueryValidator
        : AbstractValidator<GetCurrentUserQuery>
    {
        public GetCurrentUserQueryValidator()
        {
            RuleFor(q => q.UserId)
                .NotEmpty();
        }
    }
}