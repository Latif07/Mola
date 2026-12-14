using Microsoft.EntityFrameworkCore;

namespace Mola.Api.Data;

// EF Core DbContext — iskelet.
// Entity'ler (Account, Child, Device, Rule, Limit, UsageReport ...) GEREKSINIMLER.md
// netleşince eklenecek. Şimdilik boş; veri modelini önce gereksinim analizinde kesinleştiriyoruz.
public class MolaDbContext : DbContext
{
    public MolaDbContext(DbContextOptions<MolaDbContext> options) : base(options) { }

    // Örn. ileride:
    // public DbSet<Account> Accounts => Set<Account>();
    // public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}
