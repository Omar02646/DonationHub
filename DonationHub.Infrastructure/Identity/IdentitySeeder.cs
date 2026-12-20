
using DonationHub.Infrastructure.Options;
using DonationHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using System.Data;

namespace DonationHub.Infrastructure.Identity
{
    public static class IdentitySeeder
    {
        public static async Task ValidateSeedPasswordAsync(
            UserManager<ApplicationUser> userManager,
            string email,
            string fullName,
            string password,
            string configurationKey,
            TimeProvider timeProvider)
        {
            var user = new ApplicationUser(email, fullName, timeProvider.GetUtcNow().UtcDateTime);

            foreach (var validator in userManager.PasswordValidators)
            {
                var result = await validator.ValidateAsync(userManager, user, password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(error => error.Code));
                    throw new InvalidOperationException(
                        $"The seed password at '{configurationKey}' violates the Identity password policy ({errors}).");
                }
            }
        }

        public static async Task SeedRolesAsync(
            RoleManager<IdentityRole<Guid>> roleManager)
        {
            string[] roles =
            {
                "Admin",
                "CampaignManager",
                "Donor"
            };

            foreach (var role in roles)
            {
              

             var result = await  roleManager.RoleExistsAsync(role);


                

           

                if (!result)
                {
                  
                    var roleResult = await roleManager.CreateAsync(
                        new IdentityRole<Guid> { Name = role });

                    if (!roleResult.Succeeded)
                    {
                        var errors = string.Join(
                            "; ",
                            roleResult.Errors.Select(e => e.Description));

                        throw new InvalidOperationException(
                            $"Failed to create role '{role}': {errors}");
                    }

                }



            }
        }



        public static async Task SeedAdminAsync(
            UserManager<ApplicationUser> userManager,
            IOptions<SeedAdminOptions> adminOptions,
            AppDbContext dbContext,
            TimeProvider timeProvider)
        {
            var options = adminOptions.Value;

            var existingAdmin = await userManager.FindByEmailAsync(
                options.Email);

            if (existingAdmin is not null)
            {

               var userInAdminRole = await userManager.IsInRoleAsync(existingAdmin,"Admin");



                

                if (!userInAdminRole)
                {
                    throw new InvalidOperationException(
                        $"{existingAdmin.UserName} doesnt have admin role"
                        );
                
                }


              
                return;
            }

            await using var transaction =
                await dbContext.Database.BeginTransactionAsync();

            var adminUser = new ApplicationUser(
                    options.Email,
                    options.FullName,
                    timeProvider.GetUtcNow().UtcDateTime);



                var userResult = await userManager.CreateAsync(adminUser,options.Password);


                if (!userResult.Succeeded)
                {
                    var errors = string.Join(
                            "; ",
                            userResult.Errors.Select(e => e.Description));


                    throw new InvalidOperationException(
                             $"Failed to create UserAdmin : {errors}");

                }



                var roleResult = await userManager.AddToRoleAsync(
                    adminUser, "Admin");

                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(
                        "; ",
                        roleResult.Errors.Select(e => e.Description));

                    throw new InvalidOperationException(
                        $"Failed to assign Admin role: {errors}");
                }

            await transaction.CommitAsync();


        }
        }

    }

