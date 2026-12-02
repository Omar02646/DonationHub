using System.ComponentModel.DataAnnotations;

namespace DonationHub.Infrastructure.Options;

public sealed class SqlServerOptions
{
    [Required]
    public string DefaultConnection { get; set; } = string.Empty;
}
