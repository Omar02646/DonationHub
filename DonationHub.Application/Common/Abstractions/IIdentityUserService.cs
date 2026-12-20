using DonationHub.Application.Common.Models;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IIdentityUserService
    {
        Task<IdentityUserInfo?> ValidateCredentialsAsync(
            string email,
            string password,
            CancellationToken cancellationToken);


        Task<IdentityUserInfo?> GetByIdAsync(
    Guid userId,
    CancellationToken cancellationToken);
    }
}