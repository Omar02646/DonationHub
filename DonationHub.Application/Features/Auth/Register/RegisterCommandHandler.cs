
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Auth.Register
{
    public class RegisterCommandHandler
        : IRequestHandler<RegisterCommand, Result>
    {
        private readonly IIdentityAccountService _identityAccountService;
        private readonly TimeProvider _timeProvider;

        public RegisterCommandHandler(
            IIdentityAccountService identityAccountService,
            TimeProvider timeProvider)
        {
            _identityAccountService = identityAccountService;
            _timeProvider = timeProvider;
        }

        public async Task<Result> Handle(
            RegisterCommand request,
            CancellationToken cancellationToken)
        {
           

           var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

           

           var result =await _identityAccountService.CreateUserAsync(
                request.Email,
                request.FullName,
                request.Password,
                request.PreferredLanguage,
                "Donor",
                currentTime,
                cancellationToken
                );



            if (result.IsFailure)
            {
                return Result.Failure(result.Error!);
            }

            return Result.Success();
        }
    }
}
