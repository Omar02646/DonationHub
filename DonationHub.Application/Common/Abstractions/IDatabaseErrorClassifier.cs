using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IDatabaseErrorClassifier
    {
        bool IsUniqueConstraintViolation(
            DbUpdateException exception);

        bool IsForeignKeyOrCheckConstraintViolation(
            DbUpdateException exception);

        bool IsCampaignCategoryForeignKeyViolation(
              DbUpdateException exception);
    }
}