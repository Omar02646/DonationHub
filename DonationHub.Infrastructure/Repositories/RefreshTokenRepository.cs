
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly AppDbContext _dbContext;

        public RefreshTokenRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<RefreshToken?> GetByTokenHashAsync(
    string tokenHash,
    CancellationToken cancellationToken)
        {
            return await _dbContext.Set<RefreshToken>()
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    token => token.TokenHash == tokenHash,
                    cancellationToken);
        }

        public async Task<bool> TryRevokeAsync(
    Guid tokenId,
    DateTime nowUtc,
    Guid replacementTokenId,
    CancellationToken cancellationToken)
        {
            var affectedRows = await _dbContext.Set<RefreshToken>()
                .Where(token =>
                    token.Id == tokenId &&
                    token.RevokedAt == null &&
                    token.ExpiresAt > nowUtc)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        token => token.RevokedAt,
                        (DateTime?)nowUtc)
                    .SetProperty(
                        token => token.ReplacedByTokenId,
                        (Guid?)replacementTokenId),
                    cancellationToken);

            return affectedRows == 1;
        }




        public async Task<bool> TryRevokeForLogoutAsync(
      string tokenHash,
      Guid userId,
      DateTime nowUtc,
      CancellationToken cancellationToken)
        {
            var affectedRows = await _dbContext.Set<RefreshToken>()
                .Where(token =>
                    token.TokenHash == tokenHash &&
                    token.UserId == userId &&
                    token.RevokedAt == null &&
                    token.ExpiresAt > nowUtc)
                .ExecuteUpdateAsync(setters => setters
                    .SetProperty(
                        token => token.RevokedAt,
                        (DateTime?)nowUtc),
                    cancellationToken);

            return affectedRows == 1;
        }

    }
}
