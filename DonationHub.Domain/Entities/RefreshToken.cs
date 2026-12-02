
namespace DonationHub.Domain.Entities
{
    public class RefreshToken
    {
        // For EF Core
        private RefreshToken()
        {
        }

        public RefreshToken(Guid userId, string tokenHash, DateTime createdAt, DateTime expiresAt)
        {

            if (string.IsNullOrWhiteSpace(tokenHash))
            { 
                throw new ArgumentException("Token Hash Must Have Value",nameof(tokenHash));
            
            }
            ValidateUtc(createdAt, nameof(createdAt));
            ValidateUtc(expiresAt, nameof(expiresAt));

            if (expiresAt <= createdAt)
            {
                throw new ArgumentException("Expiration Must Be after Creation ",nameof(expiresAt));

            }

            Id = Guid.NewGuid();
            UserId = userId;
            TokenHash = tokenHash;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
            ReplacedByTokenId = null;
            RevokedAt = null;
        }

        public Guid Id { get; private set; }

        public Guid UserId { get; private set; }

        public string TokenHash { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime ExpiresAt { get; private set; }

        public DateTime? RevokedAt { get; private set; }

        public Guid? ReplacedByTokenId { get; private set; }

        private static void ValidateUtc(
        DateTime value,
        string parameterName)
        {
            if (value.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "Time must be UTC.",
                    parameterName);
            }
        }


        public void Revoke(DateTime nowUtc, Guid? replacedByTokenId = null)
        {
            ValidateUtc(nowUtc, nameof(nowUtc));

            if (RevokedAt is not null)
            {
                throw new InvalidOperationException(
                    "Refresh token is already revoked.");
            }

            RevokedAt = nowUtc;

            if (replacedByTokenId.HasValue)
            {
                ReplacedByTokenId = replacedByTokenId.Value;
            }
        }

        public bool IsActive(DateTime nowUtc)
        {
            ValidateUtc(nowUtc, nameof(nowUtc));

            return RevokedAt == null && ExpiresAt > nowUtc;
        }

    }
}
