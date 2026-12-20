
using DonationHub.Domain.Common;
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

        public static Result<Campaign> Create(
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
            ValidateUtc(endDate, nameof(endDate));

            var goalValidation = ValidateGoalAmount(goalAmount);

            if (goalValidation.IsFailure)
            {
                return Result<Campaign>.Failure(
                    goalValidation.Error!);
            }

            var endDateValidation =
                ValidateEndDate(endDate, nowUtc);

            if (endDateValidation.IsFailure)
            {
                return Result<Campaign>.Failure(
                    endDateValidation.Error!);
            }

            var campaign = new Campaign(
                titleAr,
                titleEn,
                descriptionAr,
                descriptionEn,
                goalAmount,
                endDate,
                categoryId,
                createdByUserId,
                nowUtc);

            return Result<Campaign>.Success(campaign);
        }

        public Result UpdateDetails(
      string titleAr,
      string titleEn,
      string descriptionAr,
      string descriptionEn,
      decimal goalAmount,
      DateTime endDate,
      Guid categoryId,
      DateTime nowUtc)
        {
            if (Status != CampaignStatus.Active)
            {
                return Result.Failure(
                    Errors.Campaign.NotActive);
            }

            ValidateUtc(nowUtc, nameof(nowUtc));
            ValidateUtc(endDate, nameof(endDate));

            var goalValidation = ValidateGoalAmount(goalAmount);

            if (goalValidation.IsFailure)
            {
                return goalValidation;
            }

            if (goalAmount < RaisedAmount)
            {
                return Result.Failure(
                    Errors.Campaign.GoalBelowRaised);
            }

            if (endDate != EndDate)
            {
                var endDateValidation =
                    ValidateEndDate(endDate, nowUtc);

                if (endDateValidation.IsFailure)
                {
                    return endDateValidation;
                }
            }

            TitleAr = titleAr;
            TitleEn = titleEn;

            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            GoalAmount = goalAmount;
            EndDate = endDate;
            CategoryId = categoryId;

            UpdatedAt = nowUtc;

            return Result.Success();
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

        private static Result ValidateGoalAmount(decimal goalAmount)
        {
            if (goalAmount <= 0)
            {
                return Result.Failure(
                    new ValidationError(
                        new Dictionary<string, string[]>
                        {
                            [nameof(GoalAmount)] = new[]
                            {
                        "Goal amount must be greater than zero."
                            }
                        }));
            }

            return Result.Success();
        }

        private static Result ValidateEndDate(
      DateTime endDate,
      DateTime nowUtc)
        {
            if (endDate <= nowUtc)
            {
                return Result.Failure(
                    Errors.Campaign.EndDateInPast);
            }

            return Result.Success();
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
