
using DonationHub.Application.Common.Abstractions;
using DonationHub.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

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

        public async Task<TEntity?> GetByIdAsync(TKey id)
        {

         var result =  await _context.Set<TEntity>().FindAsync(id);

            return result;
        }

        public async Task AddAsync(TEntity model)
        {
            await _context.Set<TEntity>().AddAsync(model);
        }

        public void Update(TEntity model)
        {
            _context.Set<TEntity>().Update(model);
        }

        public void Remove(TEntity model)
        {
            _context.Set<TEntity>().Remove(model);
        }
    }
}
