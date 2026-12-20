
using DonationHub.Domain.Common;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IIdentityAccountService
    {
        Task<Result<Guid>> CreateUserAsync(
            string email,
            string fullName,
            string password,
            string preferredLanguage,
            string role,
            DateTime nowUtc,
            CancellationToken cancellationToken);
    }
}

