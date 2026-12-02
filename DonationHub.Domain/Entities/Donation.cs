
using DonationHub.Domain.Enums;

namespace DonationHub.Domain.Entities
{
    public class Donation
    {
        // For EF Core
        private Donation()
        {
        }

        public Donation(
            Campaign campaign,
            Guid donorUserId,
            decimal amount,
            DateTime nowUtc,
            decimal minAmount,
            decimal maxAmount)
        {
            ArgumentNullException.ThrowIfNull(campaign);
            if (!campaign.CanAcceptDonation(nowUtc))
            {
                throw new InvalidOperationException("The campaign is not accepting donations.");
            }

            ValidateAmount(amount, minAmount, maxAmount);
            Status = DonationStatus.Pending;
            Id = Guid.NewGuid();
            CampaignId = campaign.Id;
            DonorUserId = donorUserId;
            Amount = amount;
            CreatedAt = nowUtc;
        }



        public Guid Id { get; private set; }

        public Guid CampaignId { get; private set; }

        public Guid DonorUserId { get; private set; }

        public decimal Amount { get; private set; }

        public DonationStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public DateTime? CompletedAt { get; private set; }

        public string? FailureReason { get; private set; }

        public string? ReceiptNumber { get; private set; }

        public string? ReceiptFileName { get; private set; }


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

        private static void ValidateAmount(
         decimal amount,
         decimal minAmount,
         decimal maxAmount)
        {
            if (amount<minAmount||
                amount>maxAmount)
            {
                throw new ArgumentException("Money Amount is Invalid",nameof(amount));
            }



        }

        internal void MarkAsSucceeded(DateTime nowUtc, string receiptNumber)
        {

            if (Status!=DonationStatus.Pending)
            {
                throw new InvalidOperationException("Only pending donations can be marked as succeeded.");

            }
            if (string.IsNullOrWhiteSpace(receiptNumber))
            {
                throw new ArgumentException(
                    "Receipt number is required.",
                    nameof(receiptNumber));
            }
            ValidateUtc(nowUtc, nameof(nowUtc));

            Status=DonationStatus.Succeeded;
            CompletedAt = nowUtc;
            ReceiptNumber=receiptNumber;
           

        }


        public void MarkAsFailed(string failureReason)
        {
            if (Status != DonationStatus.Pending)
            {
                throw new InvalidOperationException(
                    "Only pending donations can be marked as failed.");
            }

            if (string.IsNullOrWhiteSpace(failureReason))
            {
                throw new ArgumentException(
                    "Failure reason is required.",
                    nameof(failureReason));
            }

            Status = DonationStatus.Failed;
            FailureReason = failureReason;
        }

    }
}
