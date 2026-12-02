
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.Refresh
{
    public class RefreshRequest
    {
        [Required]
        public string RefreshToken { get; set; } = string.Empty;
    }
}
