using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Campaigns.Delete;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DonationHub.UnitTests.Application.Campaigns;

public class DeleteCampaignCommandHandlerTests
{
    private readonly Mock<IGenericRepository<Campaign, Guid>> _campaigns = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly DeleteCampaignCommandHandler _handler;

    public DeleteCampaignCommandHandlerTests()
    {
        _handler = new DeleteCampaignCommandHandler(_campaigns.Object, _unitOfWork.Object);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingOrAlreadyDeleted_ReturnsNotFoundWithoutWriting(bool alreadyDeleted)
    {
        var campaign = CampaignData.ActiveCampaign();
        if (alreadyDeleted)
        {
            campaign.SoftDelete(CampaignData.Utc);
        }
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, default))
            .ReturnsAsync(alreadyDeleted ? campaign : null);

        var result = await _handler.Handle(new DeleteCampaignCommand(campaign.Id), default);

        result.Error.Should().Be(Errors.Campaign.NotFound);
        _campaigns.Verify(r => r.GetByIdAsync(campaign.Id, default), Times.Once);
        _campaigns.Verify(r => r.Remove(It.IsAny<Campaign>()), Times.Never);
        _unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ExistingCampaign_StagesRemovalAndSavesOnceWithRequestToken()
    {
        using var source = new CancellationTokenSource();
        var token = source.Token;
        var campaign = CampaignData.ActiveCampaign();
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, token)).ReturnsAsync(campaign);
        _unitOfWork.Setup(u => u.CompleteAsync(token)).ReturnsAsync(1);

        var result = await _handler.Handle(new DeleteCampaignCommand(campaign.Id), token);

        result.IsSuccess.Should().BeTrue();
        _campaigns.Verify(r => r.GetByIdAsync(campaign.Id, token), Times.Once);
        _campaigns.Verify(r => r.Remove(campaign), Times.Once);
        _unitOfWork.Verify(u => u.CompleteAsync(token), Times.Once);
        _unitOfWork.VerifyNoOtherCalls();
    }

    [Fact]
    public async Task ConcurrentWriteDuringDelete_ReturnsConcurrencyConflict()
    {
        var campaign = CampaignData.ActiveCampaign();
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, default)).ReturnsAsync(campaign);
        _unitOfWork.Setup(u => u.CompleteAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());

        var result = await _handler.Handle(new DeleteCampaignCommand(campaign.Id), default);

        result.Error.Should().Be(Errors.Campaign.ConcurrencyConflict);
        _campaigns.Verify(r => r.Remove(campaign), Times.Once);
        _unitOfWork.Verify(u => u.CompleteAsync(default), Times.Once);
    }
}
