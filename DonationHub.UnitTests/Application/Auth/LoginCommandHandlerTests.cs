using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Common.Models;
using DonationHub.Application.Features.Auth.Login;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using DonationHub.UnitTests.Fixtures;
using FluentAssertions;
using Moq;

namespace DonationHub.UnitTests.Application.Auth;

public class LoginCommandHandlerTests
{
    [Fact]
    public async Task UnknownEmailAndWrongPassword_ReturnSamePublicErrorWithoutIssuingTokens()
    {
        using var source = new CancellationTokenSource();
        var token = source.Token;
        var users = new Mock<IIdentityUserService>(MockBehavior.Strict);
        var tokens = new Mock<ITokenService>();
        var refreshTokens = new Mock<IGenericRepository<RefreshToken, Guid>>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var handler = new LoginCommandHandler(users.Object, tokens.Object, refreshTokens.Object,
            unitOfWork.Object, CampaignData.Clock().Object);
        var unknown = new LoginCommand("unknown@example.test", "input-one");
        var wrong = new LoginCommand("existing@example.test", "input-two");

        // Both outcomes are null at the Identity boundary. This tests only the handler.
        users.Setup(u => u.ValidateCredentialsAsync(unknown.Email, unknown.Password, token))
            .ReturnsAsync((IdentityUserInfo?)null);
        users.Setup(u => u.ValidateCredentialsAsync(wrong.Email, wrong.Password, token))
            .ReturnsAsync((IdentityUserInfo?)null);

        var unknownResult = await handler.Handle(unknown, token);
        var wrongResult = await handler.Handle(wrong, token);

        unknownResult.IsFailure.Should().BeTrue();
        wrongResult.IsFailure.Should().BeTrue();
        unknownResult.Error.Should().Be(Errors.Auth.InvalidCredentials);
        unknownResult.Error!.Code.Should().Be("Auth.InvalidCredentials");
        unknownResult.Error.Type.Should().Be(ErrorType.Unauthorized);
        unknownResult.Error.Message.Should().Be("Invalid email or password.");
        wrongResult.Error.Should().Be(unknownResult.Error);
        users.Verify(u => u.ValidateCredentialsAsync(unknown.Email, unknown.Password, token), Times.Once);
        users.Verify(u => u.ValidateCredentialsAsync(wrong.Email, wrong.Password, token), Times.Once);
        tokens.VerifyNoOtherCalls();
        refreshTokens.Verify(r => r.AddAsync(It.IsAny<RefreshToken>(), It.IsAny<CancellationToken>()),
            Times.Never);
        unitOfWork.Verify(u => u.CompleteAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
