
using DonationHub.Application.Common.Abstractions;
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Identity;
using DonationHub.Infrastructure.Options;
using DonationHub.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Infrastructure.Seeding;

public static class DevelopmentSeeder
{
    private const string CampaignManagerFullName = "Development Campaign Manager";
    private const string DonorFullName = "Development Donor";

    public static async Task ValidatePasswordsAsync(
        UserManager<ApplicationUser> userManager,
        DevelopmentSeedOptions options,
        TimeProvider timeProvider)
    {
        await IdentitySeeder.ValidateSeedPasswordAsync(
            userManager,
            options.CampaignManagerEmail,
            CampaignManagerFullName,
            options.CampaignManagerPassword,
            $"{DevelopmentSeedOptions.SectionName}:{nameof(DevelopmentSeedOptions.CampaignManagerPassword)}",
            timeProvider);

        await IdentitySeeder.ValidateSeedPasswordAsync(
            userManager,
            options.DonorEmail,
            DonorFullName,
            options.DonorPassword,
            $"{DevelopmentSeedOptions.SectionName}:{nameof(DevelopmentSeedOptions.DonorPassword)}",
            timeProvider);
    }

    public static async Task SeedAsync(
        UserManager<ApplicationUser> userManager,
        AppDbContext dbContext,
        IGenericRepository<Category, Guid> categoryRepository,
        IUnitOfWork unitOfWork,
        DevelopmentSeedOptions options,
        TimeProvider timeProvider,
        CancellationToken cancellationToken)
    {
      
        await SeedUserAsync(
            userManager,
            options.CampaignManagerEmail,
            options.CampaignManagerPassword,
            CampaignManagerFullName,
            "CampaignManager",
            timeProvider);

       
        await SeedUserAsync(
            userManager,
            options.DonorEmail,
            options.DonorPassword,
            DonorFullName,
            "Donor"
            , timeProvider);

    
        var categories = new (string NameAr, string NameEn)[]
        {
            ("الصحة", "Health"),
            ("التعليم", "Education"),
            ("الإغاثة", "Relief"),
            ("الأيتام", "Orphans"),
            ("البيئة", "Environment")
        };

        foreach (var (nameAr, nameEn) in categories)
        {
            var existing = await dbContext.Set<Category>()
                .AsNoTracking()
                .Where(c =>
                    c.NameAr == nameAr ||
                    c.NameEn == nameEn)
                .Select(c => new
                {
                    c.NameAr,
                    c.NameEn
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (existing is not null)
            {
                if (existing.NameAr == nameAr &&
                    existing.NameEn == nameEn)
                {
                    continue;
                }

                throw new InvalidOperationException(
                    $"Category seed conflict: {nameEn}");
            }

            var category = new Category(
                nameAr,
                nameEn,
                null,
                null,
                timeProvider.GetUtcNow().UtcDateTime);

            await categoryRepository.AddAsync(category,cancellationToken);
        }

        await unitOfWork.CompleteAsync(cancellationToken);
    }

    private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        string email,
        string password,
        string fullName,
        string role,
        TimeProvider timeProvider)
    {
        var user = await userManager.FindByEmailAsync(email);

        if (user is null)
        {
            user = new ApplicationUser(
                email,
                fullName,
               timeProvider.GetUtcNow().UtcDateTime);

            var createResult =
                await userManager.CreateAsync(user, password);

            if (!createResult.Succeeded)
            {
                var errors = string.Join(
                    ", ",
                    createResult.Errors.Select(e => e.Code));

                throw new InvalidOperationException(
                    $"Failed to seed {role}: {errors}");
            }
        }

        if (!await userManager.IsInRoleAsync(user, role))
        {
            var roleResult =
                await userManager.AddToRoleAsync(user, role);

            if (!roleResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to assign role: {role}");
            }
        }
    }
}
