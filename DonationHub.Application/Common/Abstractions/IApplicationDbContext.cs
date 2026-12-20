using DonationHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DonationHub.Application.Common.Abstractions
{
    public interface IApplicationDbContext
    {
        DbSet<Category> Categories { get; }
        DbSet<Campaign> Campaigns { get; }

    }
}