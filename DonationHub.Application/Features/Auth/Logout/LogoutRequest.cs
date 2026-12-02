
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.Logout
{
    public class LogoutRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
