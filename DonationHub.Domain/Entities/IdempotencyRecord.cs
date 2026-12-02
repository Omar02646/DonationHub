
namespace DonationHub.Domain.Entities
{
    public class IdempotencyRecord
    {
        // For EF Core
        private IdempotencyRecord()
        {
        }

        public IdempotencyRecord(string key,
            Guid userId, 
            string requestHash, 
            int responseStatusCode, 
            string responseBody, 
            DateTime createdAt, 
            DateTime expiresAt)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                throw new ArgumentException(
                    "Key is required.",
                    nameof(key));
            }

            if (string.IsNullOrWhiteSpace(requestHash))
            {
                throw new ArgumentException(
                    "request Hash is required.",
                    nameof(requestHash));
            }
            ValidateUtc(createdAt,nameof(createdAt));
            ValidateUtc(expiresAt,nameof(expiresAt));
            if (expiresAt <= createdAt)
            {
                throw new ArgumentException("Expiration Must Be after Creation ");
            
            }
            Key = key;
            UserId = userId;
            RequestHash = requestHash;
            ResponseStatusCode = responseStatusCode;
            ResponseBody = responseBody;
            CreatedAt = createdAt;
            ExpiresAt = expiresAt;
        }

        public string Key { get; private set; } = null!;

        public Guid UserId { get; private set; }

        public string RequestHash { get; private set; } = null!;

        public int ResponseStatusCode { get; private set; }

        public string ResponseBody { get; private set; } = null!;

        public DateTime CreatedAt { get; private set; }

        public DateTime ExpiresAt { get; private set; }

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
    }
}
