
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Infrastructure.Options
{
    public class DonationOptions
    {
        public decimal MinAmount { get; set; } = 1.00m;

        public decimal MaxAmount { get; set; } = 10000.00m;

        [Range(1, int.MaxValue)]
        public int PendingTimeoutMinutes { get; set; } = 30;

        [Required]
        public string DefaultCurrency { get; set; } = "USD";
    }
}
