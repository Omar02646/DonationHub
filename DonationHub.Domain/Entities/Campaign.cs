
using DonationHub.Domain.Enums;
using DonationHub.Domain.Interfaces;

namespace DonationHub.Domain.Entities
{
    public class Campaign:ISoftDeletable
    {
        // For EF Core
        private Campaign()
        {
        }

        private Campaign(
            string titleAr,
            string titleEn,
            string descriptionAr,
            string descriptionEn,
            decimal goalAmount,
            DateTime endDate,
            Guid categoryId,
            Guid createdByUserId,
            DateTime nowUtc)
        {
            ValidateUtc(nowUtc, nameof(nowUtc));
            ValidateGoalAmount(goalAmount);
            ValidateEndDate(endDate, nowUtc);

            Id = Guid.NewGuid();

            TitleAr = titleAr;
            TitleEn = titleEn;
            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            GoalAmount = goalAmount;
            RaisedAmount = 0;

            EndDate = endDate;
            CategoryId = categoryId;
            CreatedByUserId = createdByUserId;

            Status = CampaignStatus.Active;

            CreatedAt = nowUtc;
            UpdatedAt = nowUtc;

            IsDeleted = false;
            DeletedAtUtc = null;
        }

        // Properties

        public Guid Id { get; private set; }

        public string TitleAr { get; private set; } = null!;
        public string TitleEn { get; private set; } = null!;

        public string DescriptionAr { get; private set; } = null!;
        public string DescriptionEn { get; private set; } = null!;

        public decimal GoalAmount { get; private set; }
        public decimal RaisedAmount { get; private set; }

        public DateTime EndDate { get; private set; }

        public Guid CategoryId { get; private set; }

        public string? BannerFileName { get; private set; }

        public CampaignStatus Status { get; private set; }

        public Guid CreatedByUserId { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

      
        public byte[] RowVersion { get; private set; } = null!;
        public bool IsDeleted { get; private set; }
        public DateTime? DeletedAtUtc { get; private set; }

        bool ISoftDeletable.IsDeleted
        {
            get => IsDeleted;
            set => IsDeleted = value;
        }

        DateTime? ISoftDeletable.DeletedAtUtc
        {
            get => DeletedAtUtc;
            set => DeletedAtUtc = value;
        }

        public static Campaign Create(
            string titleAr,
            string titleEn,
            string descriptionAr,
            string descriptionEn,
            decimal goalAmount,
            DateTime endDate,
            Guid categoryId,
            Guid createdByUserId,
            DateTime nowUtc)
        {
            return new Campaign(
                titleAr,
                titleEn,
                descriptionAr,
                descriptionEn,
                goalAmount,
                endDate,
                categoryId,
                createdByUserId,
                nowUtc);
        }


        public void UpdateDetails(
            string titleAr,
            string titleEn,
            string descriptionAr,
            string descriptionEn,
            decimal goalAmount,
            DateTime endDate,
            Guid categoryId,
            DateTime nowUtc)
        {
            
            ValidateCampaignStatus(Status);

            ValidateUtc(nowUtc, nameof(nowUtc));

            ValidateGoalAmount(goalAmount);

            if (goalAmount < RaisedAmount)
            {
                throw new ArgumentException(
                    "Goal amount cannot be less than the raised amount.",
                    nameof(goalAmount));
            }

            ValidateUtc(endDate, nameof(endDate));

            if (endDate != EndDate)
            {
                ValidateEndDate(endDate, nowUtc);
            }

            

            TitleAr = titleAr;
            TitleEn = titleEn;

            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            GoalAmount = goalAmount;
            EndDate = endDate;
            CategoryId = categoryId;

            UpdatedAt = nowUtc;
        }

        // Validation Methods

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

        private static void ValidateGoalAmount(decimal goalAmount)
        {
            if (goalAmount <= 0)
            {
                throw new ArgumentException(
                    "Goal amount must be greater than zero.",
                    nameof(goalAmount));
            }
        }

        private static void ValidateEndDate(
            DateTime endDate,
            DateTime nowUtc)
        {
            ValidateUtc(endDate, nameof(endDate));

            if (endDate <= nowUtc)
            {
                throw new ArgumentException(
                    "End date must be in the future.",
                    nameof(endDate));
            }
        }

        private static void ValidateCampaignStatus(
            CampaignStatus status)
        {
            if (status == CampaignStatus.Completed ||
                status == CampaignStatus.Expired)
            {
                throw new InvalidOperationException(
                    $"Campaign cannot be updated because its status is {status}.");
            }
        }



        public bool CanAcceptDonation(DateTime nowUtc) 
        {

            ValidateUtc(nowUtc,nameof(nowUtc));

            return !IsDeleted
             && EndDate > nowUtc
             && Status == CampaignStatus.Active;
        }

        public void RecordSuccessfulDonation(
            Donation donation,
            DateTime nowUtc,
            string receiptNumber)
        {
            ArgumentNullException.ThrowIfNull(donation);
            if (donation.CampaignId != Id)
            {
                throw new ArgumentException("The donation belongs to another campaign.", nameof(donation));
            }

            if (donation.Amount <= 0)
            {
                throw new ArgumentException("The donation amount must be greater than zero.", nameof(donation));
            }

            var raisedAmount = RaisedAmount + donation.Amount;
            donation.MarkAsSucceeded(nowUtc, receiptNumber);
            RaisedAmount = raisedAmount;

            if (Status == CampaignStatus.Active && RaisedAmount >= GoalAmount)
            {
                Status = CampaignStatus.Completed;
            }

            UpdatedAt = nowUtc;
        }



        public void ExpireIfNeeded(DateTime nowUtc)
        {
            ValidateUtc(nowUtc,nameof(nowUtc));

            if (Status == CampaignStatus.Active && 
                nowUtc >= EndDate&&
                GoalAmount>RaisedAmount) 
            { 
            
           
                
                Status=CampaignStatus.Expired;
                UpdatedAt = nowUtc;
            
            
            }
        }


        public void SoftDelete(DateTime nowUtc)
        {
            ValidateUtc(nowUtc, nameof(nowUtc));

            if (!IsDeleted)
            {
                IsDeleted = true;
                DeletedAtUtc = nowUtc;
                UpdatedAt = nowUtc;
            }
        }

    }
}
