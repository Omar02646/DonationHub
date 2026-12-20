using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Features.Campaigns.Create;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;
using Moq;

namespace DonationHub.UnitTests.Application.Campaigns;

public class CreateCampaignCommandHandlerTests
{
    private readonly Mock<IGenericRepository<Category, Guid>> _categories = new(MockBehavior.Strict);
    private readonly Mock<IGenericRepository<Campaign, Guid>> _campaigns = new(MockBehavior.Strict);
    private readonly Mock<IUnitOfWork> _unitOfWork = new(MockBehavior.Strict);
    private readonly Mock<TimeProvider> _clock = CampaignData.Clock();
    private readonly CreateCampaignCommandHandler _handler;

    public CreateCampaignCommandHandlerTests()
    {
        _handler = new CreateCampaignCommandHandler(_categories.Object, _campaigns.Object,
            _unitOfWork.Object, _clock.Object, Mock.Of<IDatabaseErrorClassifier>());
    }

    [Fact]
    public async Task MissingCategory_ReturnsNotFoundWithoutAddingOrSaving()
    {
        var command = CampaignData.NewCommand(Guid.NewGuid());
        _categories.Setup(r => r.GetByIdAsync(command.CategoryId, default)).ReturnsAsync((Category?)null);

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Category.NotFound);
        VerifyNoWrites();
    }

    [Fact]
    public async Task ValidCommand_AddsCampaignAtClockTimeAndSavesOnce()
    {
        using var source = new CancellationTokenSource();
        var token = source.Token;
        var category = CampaignData.NewCategory();
        var command = CampaignData.NewCommand(category.Id) with
        {
            EndDate = CampaignData.Now.AddDays(3).ToOffset(TimeSpan.FromHours(2))
        };
        Campaign? added = null;
        _categories.Setup(r => r.GetByIdAsync(category.Id, token)).ReturnsAsync(category);
        _campaigns.Setup(r => r.AddAsync(It.IsAny<Campaign>(), token))
            .Callback<Campaign, CancellationToken>((entity, _) => added = entity)
            .Returns(Task.CompletedTask);
        _unitOfWork.Setup(u => u.CompleteAsync(token)).ReturnsAsync(1);

        var result = await _handler.Handle(command, token);

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeEmpty();
        added.Should().NotBeNull();
        added!.Id.Should().Be(result.Value);
        added.Should().BeEquivalentTo(new
        {
            command.TitleAr, command.TitleEn, command.DescriptionAr, command.DescriptionEn,
            command.CategoryId, command.CreatedByUserId, command.GoalAmount,
            EndDate = command.EndDate.UtcDateTime,
            CreatedAt = CampaignData.Utc,
            UpdatedAt = CampaignData.Utc,
            Status = CampaignStatus.Active,
            RaisedAmount = 0m
        });
        added.EndDate.Kind.Should().Be(DateTimeKind.Utc);
        _clock.Verify(c => c.GetUtcNow(), Times.Once);
        _categories.Verify(r => r.GetByIdAsync(category.Id, token), Times.Once);
        _campaigns.Verify(r => r.AddAsync(added, token), Times.Once);
        _campaigns.VerifyNoOtherCalls();
        _unitOfWork.Verify(u => u.CompleteAsync(token), Times.Once);
    }

    [Fact]
    public async Task PastEndDate_PropagatesDomainErrorWithoutAddingOrSaving()
    {
        var category = CampaignData.NewCategory();
        var command = CampaignData.NewCommand(category.Id) with { EndDate = CampaignData.Now.AddTicks(-1) };
        _categories.Setup(r => r.GetByIdAsync(category.Id, default)).ReturnsAsync(category);

        var result = await _handler.Handle(command, default);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be(Errors.Campaign.EndDateInPast);
        VerifyNoWrites();
    }

    [Fact]
    public async Task CancelledCategoryLookup_PropagatesCancellationWithoutWriting()
    {
        var command = CampaignData.NewCommand(Guid.NewGuid());
        var token = new CancellationToken(canceled: true);
        _categories.Setup(r => r.GetByIdAsync(command.CategoryId, token))
            .Returns(Task.FromCanceled<Category?>(token));

        Func<Task> act = () => _handler.Handle(command, token);

        var exception = await act.Should().ThrowAsync<OperationCanceledException>();
        exception.Which.CancellationToken.Should().Be(token);
        VerifyNoWrites();
    }

    private void VerifyNoWrites()
    {
        _campaigns.Verify(r => r.AddAsync(It.IsAny<Campaign>(), It.IsAny<CancellationToken>()), Times.Never);
        _unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
