
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.Register
{
    public class RegisterRequest
    {
        [Required]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Password { get; set; } = string.Empty;

        [Required]
        [RegularExpression("^(en|ar)$")]
        public string PreferredLanguage { get; set; } = "en";
    }
}
