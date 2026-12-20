
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Auth.Refresh
{
    public class RefreshTokenCommandHandler
        : IRequestHandler<RefreshTokenCommand, Result<RefreshResponse>>
    {
        private readonly IIdentityUserService _identityUserService;
        private readonly ITokenService _tokenService;
        private readonly IGenericRepository<RefreshToken, Guid>
            _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public RefreshTokenCommandHandler(
            IIdentityUserService identityUserService,
            ITokenService tokenService,
            IGenericRepository<RefreshToken, Guid> refreshTokenRepository,
            IUnitOfWork unitOfWork,
            TimeProvider timeProvider)
        {
            _identityUserService = identityUserService;
            _tokenService = tokenService;
            _refreshTokenRepository = refreshTokenRepository;
            _unitOfWork = unitOfWork;
            _timeProvider = timeProvider;
        }

        public async Task<Result<RefreshResponse>> Handle(
            RefreshTokenCommand request,
            CancellationToken cancellationToken)
        {
            var tokenHash = _tokenService
                .HashRefreshToken(request.RefreshToken);

            
            var storedToken = await _unitOfWork.RefreshTokens
                .GetByTokenHashAsync(tokenHash,cancellationToken);

            if (storedToken is null)
            {
                return Result<RefreshResponse>.Failure(
                    Errors.Auth.RefreshTokenInvalid);
            }

            
            var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

          
            if (!storedToken.IsActive(currentTime))
            {
                return Result<RefreshResponse>.Failure(
                    Errors.Auth.RefreshTokenInvalid);
            }

         
            var user = await _identityUserService.GetByIdAsync(
                storedToken.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result<RefreshResponse>.Failure(
                    Errors.Auth.RefreshTokenInvalid);
            }

            
            if (!user.IsActive)
            {
                return Result<RefreshResponse>.Failure(
                    Errors.Auth.AccountDeactivated);
            }

            
            var newAccessToken = _tokenService
                .GenerateAccessToken(user, currentTime);

            var newRefreshToken = _tokenService
                .GenerateRefreshToken();

            var newRefreshTokenHash = _tokenService
                .HashRefreshToken(newRefreshToken);

            
            var newRefreshTokenEntity = new RefreshToken(
                user.Id,
                newRefreshTokenHash,
                currentTime,
                _tokenService.GetRefreshTokenExpiry(currentTime));

          
            await using var transaction =
                await _unitOfWork.BeginTransactionAsync(
                    cancellationToken);

           
            await _refreshTokenRepository
                .AddAsync(newRefreshTokenEntity,cancellationToken);

            await _unitOfWork.CompleteAsync(cancellationToken);

          
            var revoked = await _unitOfWork.RefreshTokens
                .TryRevokeAsync(
                    storedToken.Id,
                    currentTime,
                    newRefreshTokenEntity.Id,cancellationToken);

            if (!revoked)
            {
                return Result<RefreshResponse>.Failure(
                    Errors.Auth.RefreshTokenInvalid);
            }

           
            await transaction.CommitAsync(cancellationToken);

            
            return Result<RefreshResponse>.Success(
                new RefreshResponse(
                    newAccessToken,
                    newRefreshToken));
        }
    }
}
