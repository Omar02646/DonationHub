namespace DonationHub.Application.Common.Abstractions
{
    public interface IGenericRepository<TEntity,TKey>
        where TEntity : class
    {


        Task<TEntity?> GetByIdAsync(TKey id);

        Task AddAsync(TEntity model);


        void Update(TEntity model);


        void Remove(TEntity model);


    }
}