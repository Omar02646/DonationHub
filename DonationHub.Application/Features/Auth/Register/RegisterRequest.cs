
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Auth.Register
{
    public class RegisterRequest
    {
       
        public string Email { get; set; } = string.Empty;

        
        public string FullName { get; set; } = string.Empty;

       
        public string Password { get; set; } = string.Empty;

        
        public string PreferredLanguage { get; set; } = "en";
    }
}
