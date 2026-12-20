
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.Logout
{
    public class LogoutRequest
    {
       
        public string RefreshToken { get; set; } = string.Empty;
    }
}
