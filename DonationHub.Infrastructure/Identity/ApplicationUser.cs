
using Microsoft.AspNetCore.Identity;

namespace DonationHub.Infrastructure.Identity
{
    public class ApplicationUser : IdentityUser<Guid>
    {
       
        private ApplicationUser()
        {
        }

        public ApplicationUser(
            string email,
            string fullName,
            DateTime nowUtc,
            string preferredLanguage = "en")
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException(
                    "Email is required.",
                    nameof(email));
            }

            if (string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException(
                    "Full name is required.",
                    nameof(fullName));
            }

            if (preferredLanguage != "en" &&
                preferredLanguage != "ar")
            {
                throw new ArgumentException(
                    "Preferred language must be 'en' or 'ar'.",
                    nameof(preferredLanguage));
            }

            if (nowUtc.Kind != DateTimeKind.Utc)
            {
                throw new ArgumentException(
                    "Time must be UTC.",
                    nameof(nowUtc));
            }

            Id = Guid.NewGuid();

            Email = email.Trim();
            UserName = Email;

            FullName = fullName.Trim();
            PreferredLanguage = preferredLanguage;

            IsActive = true;
            CreatedAt = nowUtc;
        }



        public string FullName { get; private set; } = null!;

        public string PreferredLanguage { get; private set; } = "en";

        public bool IsActive { get; private set; } = true;

        public DateTime CreatedAt { get; private set; }



      
    }
}
