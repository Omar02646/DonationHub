
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using MediatR;

namespace DonationHub.Application.Features.Admin.Staff
{
    public class CreateStaffCommandHandler
        : IRequestHandler<CreateStaffCommand, Result<Guid>>
    {
        private readonly IIdentityAccountService _identityAccountService;
        private readonly TimeProvider _timeProvider;

        public CreateStaffCommandHandler(
            IIdentityAccountService identityAccountService,
            TimeProvider timeProvider)
        {
            _identityAccountService = identityAccountService;
            _timeProvider = timeProvider;
        }

        public async Task<Result<Guid>> Handle(
            CreateStaffCommand request,
            CancellationToken cancellationToken)
        {
            var currentTime = _timeProvider.GetUtcNow().UtcDateTime;

            
            var result = await _identityAccountService.CreateUserAsync(
                request.Email,
                request.FullName,
                request.TemporaryPassword,
                request.PreferredLanguage,
                request.Role,
                currentTime,
                cancellationToken);

          
            return result;
        }
    }
}
