
using DonationHub.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DonationHub.Infrastructure.Interceptors
{
    public class SoftDeleteInterceptor : SaveChangesInterceptor
    {

        private  readonly TimeProvider _timeProvider;

        public  SoftDeleteInterceptor(TimeProvider timeProvider)
        {
            _timeProvider = timeProvider;
        }
        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData,
            InterceptionResult<int> result)
        {
            ApplySoftDelete(eventData.Context);

            return base.SavingChanges(eventData, result);
        }

        private  void ApplySoftDelete(DbContext? context)
        {
            if (context is null)
                return;

            var entities = context.ChangeTracker
                .Entries<ISoftDeletable>()
                .Where(e => e.State == EntityState.Deleted)
                .ToList();

            foreach (var item in entities)
            {
                item.State = EntityState.Modified;

                item.Entity.IsDeleted = true;

                item.Entity.DeletedAtUtc =
                    _timeProvider.GetUtcNow().UtcDateTime;
            }
        }


        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            ApplySoftDelete(eventData.Context);

            return base.SavingChangesAsync(
                eventData,
                result,
                cancellationToken);
        }

    }
}
