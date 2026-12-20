using DonationHub.Application.Common.Behaviors;
using DonationHub.Application.Features.Auth.Logout;
using DonationHub.Application.Features.Campaigns.Create;
using DonationHub.Application.Features.Categories;
using DonationHub.Application.Features.Categories.GetAll;
using DonationHub.Domain.Common;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;
using FluentValidation;
using MediatR;
using Moq;

namespace DonationHub.UnitTests.Application.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]
    public async Task InvalidCommand_GroupsFieldErrorsAndSkipsTypedHandler()
    {
        var command = CampaignData.NewCommand(Guid.Empty) with { TitleEn = " " };
        var additional = new InlineValidator<CreateCampaignCommand>();
        additional.RuleFor(c => c.TitleEn).NotEmpty().WithMessage("Provide an English title.");
        var behavior = new ValidationBehavior<CreateCampaignCommand, Result<Guid>>(
            [new CreateCampaignCommandValidator(), additional]);
        var next = new Mock<RequestHandlerDelegate<Result<Guid>>>();

        var result = await behavior.Handle(command, next.Object, default);

        result.IsFailure.Should().BeTrue();
        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Code.Should().Be("Validation.Failed");
        error.FieldErrors.Keys.Should().BeEquivalentTo("TitleEn", "CategoryId");
        error.FieldErrors["TitleEn"].Should().HaveCount(2).And.Contain("Provide an English title.");
        error.FieldErrors["CategoryId"].Should().ContainSingle().Which.Should().NotBeNullOrWhiteSpace();
        next.Verify(call => call(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task BlankLogoutToken_SkipsHandlerReturningPlainResult()
    {
        var command = new LogoutCommand(Guid.NewGuid(), " ");
        var behavior = new ValidationBehavior<LogoutCommand, Result>([new LogoutCommandValidator()]);
        var next = new Mock<RequestHandlerDelegate<Result>>();

        var result = await behavior.Handle(command, next.Object, default);

        result.IsFailure.Should().BeTrue();
        var error = result.Error.Should().BeOfType<ValidationError>().Subject;
        error.Code.Should().Be("Validation.Failed");
        error.FieldErrors.Keys.Should().Equal("RefreshToken");
        next.Verify(call => call(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ValidCommand_InvokesHandlerOnceAndReturnsItsResult()
    {
        var command = CampaignData.NewCommand(Guid.NewGuid());
        var behavior = new ValidationBehavior<CreateCampaignCommand, Result<Guid>>(
            [new CreateCampaignCommandValidator()]);
        var expected = Result<Guid>.Success(Guid.NewGuid());
        var next = new Mock<RequestHandlerDelegate<Result<Guid>>>();
        next.Setup(call => call(It.IsAny<CancellationToken>())).ReturnsAsync(expected);

        var result = await behavior.Handle(command, next.Object, default);

        result.Should().BeSameAs(expected);
        next.Verify(call => call(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task NoValidators_ForwardsQueryAndReturnsHandlerResult()
    {
        var behavior = new ValidationBehavior<GetCategoriesQuery, Result<IReadOnlyList<CategoryResponse>>>([]);
        var expected = Result<IReadOnlyList<CategoryResponse>>.Success([]);
        var next = new Mock<RequestHandlerDelegate<Result<IReadOnlyList<CategoryResponse>>>>();
        next.Setup(call => call(It.IsAny<CancellationToken>())).ReturnsAsync(expected);

        var result = await behavior.Handle(new GetCategoriesQuery(), next.Object, default);

        result.Should().BeSameAs(expected);
        next.Verify(call => call(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CancelledRequest_PropagatesCancellationWithoutInvokingHandler()
    {
        var behavior = new ValidationBehavior<LogoutCommand, Result>([new LogoutCommandValidator()]);
        var next = new Mock<RequestHandlerDelegate<Result>>();
        var token = new CancellationToken(canceled: true);

        Func<Task> act = () => behavior.Handle(new LogoutCommand(Guid.NewGuid(), " "), next.Object, token);

        var exception = await act.Should().ThrowAsync<OperationCanceledException>();
        exception.Which.CancellationToken.Should().Be(token);
        next.Verify(call => call(It.IsAny<CancellationToken>()), Times.Never);
    }
}
