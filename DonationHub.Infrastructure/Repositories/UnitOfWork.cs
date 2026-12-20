using DonationHub.Application.Common.Abstractions;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace DonationHub.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context, IRefreshTokenRepository refreshTokens)
        {
            _context = context;
            RefreshTokens = refreshTokens;
        }

        public IRefreshTokenRepository RefreshTokens { get; }

        public async Task<int> CompleteAsync(
     CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IDbContextTransaction> BeginTransactionAsync(
    CancellationToken cancellationToken)
        {
            return await _context.Database
                .BeginTransactionAsync(cancellationToken);
        }
    }
}
