namespace DonationHub.Application.Common.Abstractions
{
    public interface IUnitOfWork
    {

        IRefreshTokenRepository RefreshTokens { get; }

        Task<int> CompleteAsync();
        
    }
}
