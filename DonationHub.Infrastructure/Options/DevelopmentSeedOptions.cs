
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Infrastructure.Options
{
    public class DevelopmentSeedOptions
    {
        public const string SectionName = "DevelopmentSeed";

        [Required]
        [EmailAddress]
        public string CampaignManagerEmail { get; set; } = string.Empty;

        [Required]
        public string CampaignManagerPassword { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string DonorEmail { get; set; } = string.Empty;

        [Required]
        public string DonorPassword { get; set; } = string.Empty;
    }
}
