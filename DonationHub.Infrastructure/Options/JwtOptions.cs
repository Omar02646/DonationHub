
using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace DonationHub.Infrastructure.Options
{
    public class JwtOptions
    {
        internal const string InvalidRefreshTokenLifetime =
            "Jwt:RefreshTokenExpiryDays must be positive and allow an expiry within the DateTime range.";

        [Required]
        [MinLength(32)]
        public string SecretKey { get; set; } = string.Empty;

        [Required]
        public string Issuer { get; set; } = string.Empty;

        [Required]
        public string Audience { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int ExpiryMinutes { get; set; }

        [Range(1, int.MaxValue)]
        public int RefreshTokenExpiryDays { get; set; }

      

        internal DateTime GetRefreshTokenExpiry(DateTime nowUtc)
        {
            if (!CanSetRefreshTokenExpiry(nowUtc))
            {
                throw new OptionsValidationException(
                    Microsoft.Extensions.Options.Options.DefaultName,
                    typeof(JwtOptions),
                    [InvalidRefreshTokenLifetime]);
            }

            return nowUtc.AddDays(RefreshTokenExpiryDays);
        }

        internal bool CanSetRefreshTokenExpiry(DateTime nowUtc) =>
            RefreshTokenExpiryDays > 0 &&
            RefreshTokenExpiryDays <= (DateTime.MaxValue - nowUtc).Ticks / TimeSpan.TicksPerDay;
    }
}
