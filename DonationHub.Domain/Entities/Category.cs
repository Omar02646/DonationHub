using DonationHub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;



namespace DonationHub.Domain.Entities
{
    public class Category
    {
        private Category()
        {
            // For EF Core
        }

        public Category(
            string nameAr,
            string nameEn,
            string? descriptionAr,
            string? descriptionEn,
            DateTime nowUtc)
        {
            if (!CategoryValidation(nameAr, nameEn))
            {
                throw new ArgumentException(
                    "Arabic and English names are required and must not exceed 100 characters.");
            }

            ValidateUtc(nowUtc);

            Id = Guid.NewGuid();

            NameAr = nameAr.Trim();
            NameEn = nameEn.Trim();

            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            CreatedAt = nowUtc;
            UpdatedAt = nowUtc;
        }

        public Guid Id { get; private set; }

        public string NameAr { get; private set; } = null!;
        public string NameEn { get; private set; } = null!;

        public string? DescriptionAr { get; private set; }
        public string? DescriptionEn { get; private set; }

        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        public void UpdateDetails(
            string nameAr,
            string nameEn,
            string? descriptionAr,
            string? descriptionEn,
            DateTime nowUtc)
        {
            if (!CategoryValidation(nameAr, nameEn))
            {
                throw new ArgumentException(
                    "Arabic and English names are required and must not exceed 100 characters.");
            }

            ValidateUtc(nowUtc);

            NameAr = nameAr.Trim();
            NameEn = nameEn.Trim();

            DescriptionAr = descriptionAr;
            DescriptionEn = descriptionEn;

            UpdatedAt = nowUtc;
        }

        private static bool CategoryValidation(
            string? nameAr,
            string? nameEn)
        {
            return IsValidName(nameAr)
                && IsValidName(nameEn);
        }

        private static bool IsValidName(string? name)
        {
            return !string.IsNullOrWhiteSpace(name)
                && name.Trim().Length <= 100;
        }

        private static void ValidateUtc(DateTime nowUtc)
        {
            if (nowUtc.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "Time must be UTC.",
                    nameof(nowUtc));
            }
        }

        public Result EnsureCanBeDeleted(bool hasCampaigns)
        {
            if (hasCampaigns)
            {
                return Result.Failure(
                    Errors.Category.HasCampaigns);
            }

            return Result.Success();
        }
    }
}
