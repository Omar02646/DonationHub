
using DonationHub.Domain.Enums;

namespace DonationHub.Domain.Entities
{
    public class PaymentAttempt
    {
        // For EF Core
        private PaymentAttempt()
        {
        }

       

        public PaymentAttempt(
            Guid donationId,
        string stripeCheckoutSessionId,
        decimal amount,
        DateTime nowUtc
            )
        {
            ValidateUtc(nowUtc,nameof(nowUtc));


            Id = Guid.NewGuid();

            DonationId = donationId;    
            StripeCheckoutSessionId= stripeCheckoutSessionId;

            Amount = amount;

            Status = PaymentAttemptStatus.Created;

            CreatedAt = nowUtc; 
            UpdatedAt = nowUtc;



            
        }

        public Guid Id { get; private set; }

        public Guid DonationId { get; private set; }

        public string StripeCheckoutSessionId { get; private set; } = null!;

        public string? StripePaymentIntentId { get; private set; }

        public decimal Amount { get; private set; }

        public PaymentAttemptStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime UpdatedAt { get; private set; }

        public string? FailureCode { get; private set; }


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

        public void MarkAsSucceeded(
    DateTime nowUtc,
    string? stripePaymentIntentId)
        {

            if (Status != PaymentAttemptStatus.Created)
            {
                throw new InvalidOperationException("Only Created Payments Can be Marked As Succeeded");
            
            
            }
            ValidateUtc(nowUtc, nameof(nowUtc));

            if (stripePaymentIntentId is not null)
            { 
                StripePaymentIntentId = stripePaymentIntentId;  
            }

            Status = PaymentAttemptStatus.Succeeded;    
            UpdatedAt = nowUtc; 
            
        }



        public void MarkAsFailed(
            DateTime nowUtc,
            string? failureCode)
        {
            if (Status != PaymentAttemptStatus.Created)
            {
                throw new InvalidOperationException(
                    "Only created payment attempts can be marked as failed.");
            }

            ValidateUtc(nowUtc, nameof(nowUtc));

            Status = PaymentAttemptStatus.Failed;
            FailureCode = failureCode;
            UpdatedAt = nowUtc;
        }
        public void MarkAsExpired(DateTime nowUtc)
        {
            if (Status != PaymentAttemptStatus.Created)
            {
                throw new InvalidOperationException(
                    "Only created payment attempts can be marked as Expired.");
            }
            ValidateUtc(nowUtc, nameof(nowUtc));


            Status = PaymentAttemptStatus.Expired;
            UpdatedAt = nowUtc;
        }


    }
}
