
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Logout
{
    public class LogoutCommandHandler
        : IRequestHandler<LogoutCommand, Result>
    {
        private readonly ITokenService _tokenService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public LogoutCommandHandler(
            ITokenService tokenService,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _tokenService = tokenService;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            LogoutCommand request,
            CancellationToken cancellationToken)
        {
           
            cancellationToken.ThrowIfCancellationRequested();

            var tokenHash = _tokenService
                .HashRefreshToken(request.RefreshToken);

           
            var currentTime = _timeProvider
                .GetUtcNow().UtcDateTime;

            
            var revoked = await _unitOfWork.RefreshTokens
                .TryRevokeForLogoutAsync(
                    tokenHash,
                    request.UserId,
                    currentTime,cancellationToken);

           
            if (!revoked)
            {
                return Result.Failure(
                    Errors.Auth.RefreshTokenInvalid);
            }

            
            return Result.Success();
        }
    }
}
