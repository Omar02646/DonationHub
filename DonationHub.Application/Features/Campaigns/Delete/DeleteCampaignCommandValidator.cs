using FluentValidation;

namespace DonationHub.Application.Features.Campaigns.Delete;

public sealed class DeleteCampaignCommandValidator : AbstractValidator<DeleteCampaignCommand>
{
    public DeleteCampaignCommandValidator()
    {
        RuleFor(command => command.Id).NotEmpty();
    }
}
