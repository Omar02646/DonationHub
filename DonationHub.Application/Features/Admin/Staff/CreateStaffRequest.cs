
using System.ComponentModel.DataAnnotations;

namespace DonationHub.Application.Features.Admin.Staff
{
    public class CreateStaffRequest
    {
      
        public string Email { get; set; } = string.Empty;

        
        public string FullName { get; set; } = string.Empty;

        
        public string TemporaryPassword { get; set; } = string.Empty;

        
        public string Role { get; set; } = string.Empty;

        public string PreferredLanguage { get; set; } = "en";
    }
}
