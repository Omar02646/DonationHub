
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace DonationHub.Infrastructure.Identity
{
    public class IdentityUserService : IIdentityUserService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public IdentityUserService(
            UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }

        public async Task<IdentityUserInfo?> ValidateCredentialsAsync(
       string email,
       string password,
       CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager.FindByEmailAsync(email);

            cancellationToken.ThrowIfCancellationRequested();

            if (user is null)
            {
                return null;
            }

            var isPasswordValid =
                await _userManager.CheckPasswordAsync(user, password);

            cancellationToken.ThrowIfCancellationRequested();

            if (!isPasswordValid)
            {
                return null;
            }

            return await MapUserAsync(user, cancellationToken);
        }


        public async Task<IdentityUserInfo?> GetByIdAsync(
            Guid userId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var user = await _userManager
                .FindByIdAsync(userId.ToString());

            cancellationToken.ThrowIfCancellationRequested();

            if (user is null)
            {
                return null;
            }

            return await MapUserAsync(user, cancellationToken);
        }

        private async Task<IdentityUserInfo> MapUserAsync(
     ApplicationUser user,
     CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var roles = await _userManager.GetRolesAsync(user);

            cancellationToken.ThrowIfCancellationRequested();


            return new IdentityUserInfo(
                user.Id,
                user.Email ?? throw new InvalidOperationException(
                    "User email is missing."),
                user.IsActive,
                roles.ToArray(),
                user.FullName,
                user.PreferredLanguage);
        }

    }
}
