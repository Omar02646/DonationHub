using DonationHub.Application.Common.Models;

namespace DonationHub.Application.Common.Abstractions
{
    public interface ITokenService
    {
        string GenerateAccessToken(
            IdentityUserInfo user,
            DateTime nowUtc);

        string GenerateRefreshToken();

        string HashRefreshToken(string refreshToken);

        DateTime GetRefreshTokenExpiry(DateTime nowUtc);
    }
}