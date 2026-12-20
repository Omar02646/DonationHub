using Microsoft.EntityFrameworkCore.Storage;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IUnitOfWork
    {
        IRefreshTokenRepository RefreshTokens { get; }

        Task<int> CompleteAsync(
        CancellationToken cancellationToken = default);

        Task<IDbContextTransaction> BeginTransactionAsync(
            CancellationToken cancellationToken);
    }
}