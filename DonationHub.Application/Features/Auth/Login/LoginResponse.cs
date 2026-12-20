namespace DonationHub.Application.Features.Auth.Login
{
    public record LoginResponse(
        string AccessToken,
        string RefreshToken);
}