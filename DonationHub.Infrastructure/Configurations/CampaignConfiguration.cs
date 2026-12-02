using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DonationHub.Infrastructure.Identity;

namespace DonationHub.Infrastructure.Configurations
{
    public class CampaignConfiguration
        : IEntityTypeConfiguration<Campaign>
    {
        public void Configure(EntityTypeBuilder<Campaign> builder)
        {

            builder.HasKey(c => c.Id);

            builder.Property(c => c.GoalAmount)
                .HasPrecision(18, 2);


            builder.Property(c => c.RaisedAmount)
                .HasPrecision(18, 2);

            builder.Property(c => c.RowVersion)
                .IsRowVersion();


            builder.HasIndex(c => c.CategoryId);

            builder.Property(c => c.TitleAr)
                .IsRequired();

            builder.Property(c => c.TitleEn)
                .IsRequired();

            builder.Property(c => c.DescriptionAr)
                .IsRequired();


            builder.Property(c => c.DescriptionEn)
                .IsRequired();

            builder.HasQueryFilter(c => !c.IsDeleted);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);


        }
    }
}