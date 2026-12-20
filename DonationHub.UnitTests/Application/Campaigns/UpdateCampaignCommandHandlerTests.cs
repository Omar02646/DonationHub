using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Campaigns.Update;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;

namespace DonationHub.UnitTests.Application.Campaigns;

public class UpdateCampaignCommandHandlerTests
{
    private readonly Mock<IGenericRepository<Campaign, Guid>> _campaigns = new();
    private readonly Mock<IGenericRepository<Category, Guid>> _categories = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _unitOfWork = new(MockBehavior.Strict);
    private readonly UpdateCampaignCommandHandler _handler;

    public UpdateCampaignCommandHandlerTests()
    {
        _handler = new UpdateCampaignCommandHandler(_campaigns.Object, _categories.Object,
            _unitOfWork.Object, CampaignData.Clock().Object, Mock.Of<IDatabaseErrorClassifier>());
    }

    [Fact]
    public async Task UnknownCampaign_ReturnsNotFoundWithoutSaving()
    {
        var command = NewUpdate(Guid.NewGuid(), Guid.NewGuid());
        _campaigns.Setup(r => r.GetByIdAsync(command.Id, default)).ReturnsAsync((Campaign?)null);

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.NotFound);
        _campaigns.Verify(r => r.GetByIdAsync(command.Id, default), Times.Once);
        _unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task StaleClientVersion_ReturnsConflictBeforeMutationOrSave()
    {
        var campaign = CampaignData.ActiveCampaign();
        var command = NewUpdate(campaign.Id, campaign.CategoryId);
        SetDatabaseRowVersion(campaign, [0, 0, 0, 0, 0, 0, 0, 2]);
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, default)).ReturnsAsync(campaign);

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.ConcurrencyConflict);
        campaign.TitleEn.Should().Be("Books");
        _campaigns.Verify(r => r.GetByIdAsync(campaign.Id, default), Times.Once);
        _campaigns.VerifyNoOtherCalls();
        _unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task MatchingVersion_SaveThrowsConcurrencyException_ReturnsConflict()
    {
        var campaign = CampaignData.ActiveCampaign();
        var command = NewUpdate(campaign.Id, campaign.CategoryId);
        SetDatabaseRowVersion(campaign, command.RowVersion.ToArray());
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, default)).ReturnsAsync(campaign);
        _unitOfWork.Setup(u => u.CompleteAsync(default)).ThrowsAsync(new DbUpdateConcurrencyException());

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.ConcurrencyConflict);
        _campaigns.Verify(r => r.SetOriginalValue(campaign, c => c.RowVersion, command.RowVersion), Times.Once);
        _unitOfWork.Verify(u => u.CompleteAsync(default), Times.Once);
    }

    [Fact]
    public async Task ValidUpdate_SavesWithOriginalClientVersionAndReturnsNewVersion()
    {
        using var source = new CancellationTokenSource();
        var token = source.Token;
        var campaign = CampaignData.ActiveCampaign();
        var category = CampaignData.NewCategory();
        var command = NewUpdate(campaign.Id, category.Id);
        SetDatabaseRowVersion(campaign, command.RowVersion.ToArray());
        byte[] nextVersion = [0, 0, 0, 0, 0, 0, 0, 2];
        _campaigns.Setup(r => r.GetByIdAsync(campaign.Id, token)).ReturnsAsync(campaign);
        _categories.Setup(r => r.GetByIdAsync(category.Id, token)).ReturnsAsync(category);
        _unitOfWork.Setup(u => u.CompleteAsync(token))
            .Callback(() => SetDatabaseRowVersion(campaign, nextVersion))
            .ReturnsAsync(1);

        var result = await _handler.Handle(command, token);

        result.IsSuccess.Should().BeTrue();
        campaign.Should().BeEquivalentTo(new
        {
            command.TitleAr, command.TitleEn, command.DescriptionAr, command.DescriptionEn,
            command.CategoryId, command.GoalAmount, EndDate = command.EndDate.UtcDateTime
        });
        result.Value.Id.Should().Be(campaign.Id);
        result.Value.RowVersion.Should().Equal(nextVersion);
        _categories.Verify(r => r.GetByIdAsync(category.Id, token), Times.Once);
        _campaigns.Verify(r => r.GetByIdAsync(campaign.Id, token), Times.Once);
        _campaigns.Verify(r => r.SetOriginalValue(campaign, c => c.RowVersion, command.RowVersion), Times.Once);
        _unitOfWork.Verify(u => u.CompleteAsync(token), Times.Once);
    }

    private static UpdateCampaignCommand NewUpdate(Guid id, Guid categoryId) =>
        new(id, "أقلام", "Pens", "أقلام للطلاب", "Pens for students",
            125m, CampaignData.Now.AddDays(15), categoryId, [0, 0, 0, 0, 0, 0, 0, 1]);

    // Only SQL Server supplies this metadata. Leave all business state to the domain.
    private static void SetDatabaseRowVersion(Campaign campaign, byte[] version) =>
        typeof(Campaign).GetProperty(nameof(Campaign.RowVersion))!.SetValue(campaign, version);
}
