using DonationHub.Application.Common.Abstractions;
using DonationHub.Infrastructure.Persistence;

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

        public async Task<int> CompleteAsync()
        {
          return await _context.SaveChangesAsync();
        }
    }
}
