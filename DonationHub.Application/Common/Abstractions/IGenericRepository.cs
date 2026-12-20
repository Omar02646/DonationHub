
using System.Linq.Expressions;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IGenericRepository<TEntity, TKey>
        where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(
            TKey id,
            CancellationToken cancellationToken);

        Task AddAsync(
            TEntity model,
            CancellationToken cancellationToken);

        void Update(TEntity model);

        void SetOriginalValue<TProperty>(
            TEntity model,
            Expression<Func<TEntity, TProperty>> property,
            TProperty value);

        void Remove(TEntity model);
    }
}
