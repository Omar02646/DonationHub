
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Admin.Staff
{
    public class CreateStaffRequest
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string TemporaryPassword { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = string.Empty;

        [RegularExpression("^(en|ar)$")]
        public string PreferredLanguage { get; set; } = "en";
    }
}
