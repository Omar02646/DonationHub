
using DonationHub.Domain.Entities;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IRefreshTokenRepository
    {
        Task<RefreshToken?> GetByTokenHashAsync(
            string tokenHash);

        Task<bool> TryRevokeAsync(
            Guid tokenId,
            DateTime nowUtc,
            Guid replacementTokenId);


        Task<bool> TryRevokeForLogoutAsync(
            string tokenHash,
            Guid userId,
            DateTime nowUtc);
    }
}
