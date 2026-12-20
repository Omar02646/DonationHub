using DonationHub.Application.Common.Abstractions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Persistence
{
    public class SqlServerErrorClassifier
        : IDatabaseErrorClassifier
    {
        public bool IsUniqueConstraintViolation(
            DbUpdateException exception)
        {
            return exception.InnerException is SqlException sqlEx
                && (sqlEx.Number == 2601 ||
                    sqlEx.Number == 2627);
        }


        public bool IsForeignKeyOrCheckConstraintViolation(
             DbUpdateException exception)
        {
            return exception.InnerException is SqlException sqlEx
                && sqlEx.Number == 547;
        }


        public bool IsCampaignCategoryForeignKeyViolation(
         DbUpdateException exception)
        {
            const string constraintName =
                "FK_Campaigns_Categories_CategoryId";

            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            foreach (SqlError error in sqlException.Errors)
            {
                if (error.Number == 547 &&
                    error.Message.Contains(
                        $"\"{constraintName}\"",
                        StringComparison.Ordinal))
                {
                    return true;
                }
            }

            return false;
        }
    }
}