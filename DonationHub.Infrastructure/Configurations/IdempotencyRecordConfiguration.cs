using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DonationHub.Infrastructure.Configurations
{
    public class IdempotencyRecordConfiguration
        : IEntityTypeConfiguration<IdempotencyRecord>
    {
        public void Configure(EntityTypeBuilder<IdempotencyRecord> builder)
        {
            builder.HasKey(i => new { i.UserId, i.Key });

            builder.Property(i => i.Key)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(i => i.RequestHash)
                .IsRequired();

            builder.Property(i => i.ResponseBody)
                .IsRequired();
        }
    }
}