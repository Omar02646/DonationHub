using System.ComponentModel.DataAnnotations;

namespace DonationHub.Infrastructure.Options
{
    public class SeedAdminOptions
    {

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]

        public string FullName { get; set; } = string.Empty;

        
    }
}