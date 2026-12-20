
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Domain.Entities;
using MediatR;

namespace DonationHub.Application.Features.Auth.Login
{
    public class LoginCommandHandler
        : IRequestHandler<LoginCommand, Result<LoginResponse>>
    {
        private readonly IIdentityUserService _identityUserService;
        private readonly ITokenService _tokenService;
        private readonly IGenericRepository<RefreshToken, Guid>
            _refreshTokenRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly TimeProvider _timeProvider;

        public LoginCommandHandler(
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

        public async Task<Result<LoginResponse>> Handle(
            LoginCommand request,
            CancellationToken cancellationToken)
        {
            
          var user = await _identityUserService
                .ValidateCredentialsAsync(request.Email,request.Password,cancellationToken);

            
            if(user is null)
            {

                return Result<LoginResponse>.Failure(Errors.Auth.InvalidCredentials);

            }

            if (!user.IsActive)
            {
                return Result<LoginResponse>.Failure(Errors.Auth.AccountDeactivated);

            }

            
            var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

           
           var accessToken = _tokenService.GenerateAccessToken(user, currentTime);

            

            var refreshToken = _tokenService.GenerateRefreshToken();
            
            var refreshTokenHash =
            _tokenService.HashRefreshToken(refreshToken);
            
            var refreshTokenEntity = new RefreshToken(
    user.Id,
    refreshTokenHash,
    currentTime,
    _tokenService.GetRefreshTokenExpiry(currentTime));
            
            await _refreshTokenRepository.AddAsync(refreshTokenEntity,cancellationToken);

            
            await _unitOfWork.CompleteAsync(cancellationToken);

            return Result<LoginResponse>.Success(
    new LoginResponse(accessToken, refreshToken));
        }
    }
}
