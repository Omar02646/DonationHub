
using DonationHub.Domain.Entities;
using DonationHub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using DonationHub.Application.Common.Abstractions;

namespace DonationHub.Infrastructure.Persistence
{
    public class AppDbContext
        : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>,IApplicationDbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AppDbContext).Assembly);
        }



        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Campaign> Campaigns { get; set; } = null!;

        public DbSet<Donation> Donations { get; set; } = null!;

        public DbSet<PaymentAttempt> PaymentAttempts { get; set; } = null!;

        public DbSet<RefreshToken> RefreshTokens { get; set; } = null!;

        public DbSet<ProcessedStripeEvent> ProcessedStripeEvents { get; set; } = null!;

        public DbSet<IdempotencyRecord> IdempotencyRecords { get; set; } = null!;

    }
}
