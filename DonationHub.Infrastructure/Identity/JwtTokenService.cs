
using DonationHub.Application.Common.Abstractions;
using DonationHub.Application.Common.Models;
using DonationHub.Infrastructure.Options;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DonationHub.Infrastructure.Identity
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _jwtOptions;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _jwtOptions = options.Value;
        }

        public string GenerateAccessToken(
            IdentityUserInfo user,
            DateTime nowUtc)
        {
            var authClaims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    user.Id.ToString()),

                new Claim(
                    ClaimTypes.Email,
                    user.Email)
            };

            foreach (var role in user.Roles)
            {
                authClaims.Add(
                    new Claim(ClaimTypes.Role, role));
            }

            var secretKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

            var accessToken = new JwtSecurityToken(
                issuer: _jwtOptions.Issuer,
                audience: _jwtOptions.Audience,
                claims: authClaims,
                expires: nowUtc.AddMinutes(_jwtOptions.ExpiryMinutes),
                signingCredentials: new SigningCredentials(
                    secretKey,
                    SecurityAlgorithms.HmacSha256Signature));

            return new JwtSecurityTokenHandler()
                .WriteToken(accessToken);
        }

        public string GenerateRefreshToken()
        {
            byte[] randomBytes =
                RandomNumberGenerator.GetBytes(64);

            return Convert.ToBase64String(randomBytes);
        }

        public string HashRefreshToken(string refreshToken)
        {
            var bytes = Encoding.UTF8.GetBytes(refreshToken);

            var hash = SHA256.HashData(bytes);

            return Convert.ToHexString(hash);
        }

        public DateTime GetRefreshTokenExpiry(DateTime nowUtc)
        {
            return _jwtOptions.GetRefreshTokenExpiry(nowUtc);
        }
    }
}
