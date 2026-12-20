using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Common;
using DonationHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;

namespace DonationHub.Infrastructure.Identity
{
    public class IdentityAccountService
        : IIdentityAccountService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly AppDbContext _dbContext;

        public IdentityAccountService(
            UserManager<ApplicationUser> userManager,
            AppDbContext dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }


        private async Task<Result<Guid>> CreateUserInternalAsync(
            string email,
            string fullName,
            string password,
            string preferredLanguage,
            string role,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

          
            var existingUser =
                await _userManager.FindByEmailAsync(email);

            cancellationToken.ThrowIfCancellationRequested();


            if (existingUser is not null)
            {
                return Result<Guid>.Failure(
                    Errors.Auth.EmailAlreadyExists);
            }

            
            await using var transaction =
                await _dbContext.Database
                    .BeginTransactionAsync(cancellationToken);

            
            var user = new ApplicationUser(
                email,
                fullName,
                nowUtc,
                preferredLanguage);

            cancellationToken.ThrowIfCancellationRequested();

            var userResult =
                await _userManager.CreateAsync(user, password);

            cancellationToken.ThrowIfCancellationRequested();

            if (!userResult.Succeeded)
            {
                var duplicateEmail = userResult.Errors.Any(e =>
                    e.Code == "DuplicateEmail" ||
                    e.Code == "DuplicateUserName");

                if (duplicateEmail)
                {
                    return Result<Guid>.Failure(
                        Errors.Auth.EmailAlreadyExists);
                }

                return Result<Guid>.Failure(
                    Errors.Validation.Failed with
                    {
                        Message = string.Join("; ",
                            userResult.Errors.Select(e => e.Description))
                    });
            }

            
            cancellationToken.ThrowIfCancellationRequested();

            var roleResult =
                await _userManager.AddToRoleAsync(user, role);

            cancellationToken.ThrowIfCancellationRequested();

            if (!roleResult.Succeeded)
            {
                return Result<Guid>.Failure(
                    Errors.Validation.Failed with
                    {
                        Message = string.Join("; ",
                            roleResult.Errors.Select(e => e.Description))
                    });
            }

            
            await transaction.CommitAsync(cancellationToken);

            
            return Result<Guid>.Success(user.Id);
        }


        private static bool IsDuplicateUserEmail(
            DbUpdateException exception)
        {
            if (exception.InnerException is not SqlException sqlException)
            {
                return false;
            }

            foreach (SqlError error in sqlException.Errors)
            {
                if (error.Number is not (2601 or 2627))
                {
                    continue;
                }

                var fields = error.Message.Split('\'', 5);

                if (fields.Length != 5)
                {
                    continue;
                }

                var table = error.Number == 2601
                    ? fields[1]
                    : fields[3];

                var index = error.Number == 2601
                    ? fields[3]
                    : fields[1];

                if ((table == "AspNetUsers" ||
                     table.EndsWith(".AspNetUsers", StringComparison.Ordinal))
                    && index is "EmailIndex" or "UserNameIndex")
                {
                    return true;
                }
            }

            return false;
        }




        public async Task<Result<Guid>> CreateUserAsync(
            string email,
            string fullName,
            string password,
            string preferredLanguage,
            string role,
            DateTime nowUtc,
            CancellationToken cancellationToken)
        {
            const int maxRetries = 3;

            for (var attempt = 0; ; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    return await CreateUserInternalAsync(
                        email,
                        fullName,
                        password,
                        preferredLanguage,
                        role,
                        nowUtc,
                        cancellationToken);
                }
                catch (DbUpdateException ex)
                    when (IsDuplicateUserEmail(ex))
                {
                    _dbContext.ChangeTracker.Clear();

                    return Result<Guid>.Failure(
                        Errors.Auth.EmailAlreadyExists);
                }
                catch (Exception ex)
                    when (attempt < maxRetries &&
                          ex.GetBaseException() is SqlException
                          {
                              Number: 1205
                          })
                {
                    _dbContext.ChangeTracker.Clear();

                    await Task.Delay(
                        Random.Shared.Next(20, 60) * (attempt + 1),
                        cancellationToken);
                }
            }
        }

    }
}