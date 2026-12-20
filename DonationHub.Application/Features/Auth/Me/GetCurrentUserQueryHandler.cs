
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Me
{
    public class GetCurrentUserQueryHandler
        : IRequestHandler<GetCurrentUserQuery, Result<MeResponse>>
    {
        private readonly IIdentityUserService _identityUserService;

        public GetCurrentUserQueryHandler(
            IIdentityUserService identityUserService)
        {
            _identityUserService = identityUserService;
        }

        public async Task<Result<MeResponse>> Handle(
            GetCurrentUserQuery request,
            CancellationToken cancellationToken)
        {
            var user = await _identityUserService.GetByIdAsync(
                request.UserId,
                cancellationToken);

            if (user is null)
            {
                return Result<MeResponse>.Failure(
                    Errors.Auth.InvalidCredentials);
            }

            var response = new MeResponse(
                user.Id,
                user.Email,
                user.FullName,
                user.PreferredLanguage,
                user.Roles);

            return Result<MeResponse>.Success(response);
        }
    }
}
