
namespace DonationHub.Domain.Entities
{
    public class ProcessedStripeEvent
    {
        // For EF Core
        private ProcessedStripeEvent()
        {
        }


        public ProcessedStripeEvent(
            string eventId,
            string type,
            DateTime processedAtUtc)
        {
            if (string.IsNullOrWhiteSpace(eventId))
            {
                throw new ArgumentException(
                    "Event ID is required.",
                    nameof(eventId));
            }

            if (string.IsNullOrWhiteSpace(type))
            {
                throw new ArgumentException(
                    "Event type is required.",
                    nameof(type));
            }

            ValidateUtc(processedAtUtc, nameof(processedAtUtc));

            EventId = eventId;
            Type = type;
            ProcessedAt = processedAtUtc;
        }


    
        public string EventId { get; private set; } = null!;

        public string Type { get; private set; } = null!;

        public DateTime ProcessedAt { get; private set; }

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
