
using DonationHub.Application.Common.Abstractions;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DonationHub.Infrastructure.Repositories
{
    public class GenericRepository<TEntity, TKey>
        : IGenericRepository<TEntity, TKey>
        where TEntity : class
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<TEntity?> GetByIdAsync(
    TKey id,
    CancellationToken cancellationToken)
        {
            return await _context.Set<TEntity>()
                .FindAsync(
                    new object?[] { id },
                    cancellationToken);
        }

        public async Task AddAsync(
     TEntity model,
     CancellationToken cancellationToken)
        {
            await _context.Set<TEntity>()
                .AddAsync(model, cancellationToken);
        }

        public void Update(TEntity model)
        {
            _context.Set<TEntity>().Update(model);
        }

        public void SetOriginalValue<TProperty>(
            TEntity model,
            Expression<Func<TEntity, TProperty>> property,
            TProperty value)
        {
            _context.Entry(model).Property(property).OriginalValue = value;
        }

        public void Remove(TEntity model)
        {
            _context.Set<TEntity>().Remove(model);
        }
    }
}
