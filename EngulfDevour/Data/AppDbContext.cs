using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EngulfDevour.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<IdentityUser>(options)
{
    public DbSet<BalanceSheetItem> BalanceSheetItems => Set<BalanceSheetItem>();
    public DbSet<ReserveItem> ReserveItems => Set<ReserveItem>();
    public DbSet<ContactSubmission> ContactSubmissions => Set<ContactSubmission>();
    public DbSet<BlogPost> BlogPosts => Set<BlogPost>();
}

public enum BalanceSheetCategory { Asset, Liability }

public sealed class BalanceSheetItem
{
    public int Id { get; set; }
    public BalanceSheetCategory Category { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }
}

public enum ReserveFrequency { Weekly, Monthly, Yearly }

public sealed class ReserveItem
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }
    public ReserveFrequency Frequency { get; set; } = ReserveFrequency.Yearly;
    public int? DayOfMonth { get; set; }
    public int UsefulLife { get; set; } = 10;
}