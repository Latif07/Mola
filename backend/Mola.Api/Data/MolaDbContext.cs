using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Mola.Api.Models;

namespace Mola.Api.Data;

// Ebeveyn kimliği için Identity tabloları + uygulamanın kendi tabloları.
public class MolaDbContext : IdentityDbContext<AppUser, IdentityRole<Guid>, Guid>
{
    public MolaDbContext(DbContextOptions<MolaDbContext> options) : base(options) { }

    public DbSet<Child> Children => Set<Child>();
    public DbSet<Device> Devices => Set<Device>();
    public DbSet<DeviceApp> DeviceApps => Set<DeviceApp>();
    public DbSet<Rule> Rules => Set<Rule>();
    public DbSet<UsageReport> UsageReports => Set<UsageReport>();
    public DbSet<PairingCode> PairingCodes => Set<PairingCode>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b); // Identity tablo yapılandırması

        b.Entity<Child>(e =>
        {
            e.HasOne(c => c.Parent).WithMany(u => u.Children)
                .HasForeignKey(c => c.ParentId).OnDelete(DeleteBehavior.Cascade);
            e.Property(c => c.Name).HasMaxLength(100).IsRequired();
            e.Property(c => c.AvatarColor).HasMaxLength(20);
        });

        b.Entity<Device>(e =>
        {
            e.HasOne(d => d.Child).WithMany(c => c.Devices)
                .HasForeignKey(d => d.ChildId).OnDelete(DeleteBehavior.Cascade);
            e.Property(d => d.DeviceName).HasMaxLength(200);
        });

        b.Entity<DeviceApp>(e =>
        {
            e.HasOne(a => a.Device).WithMany(d => d.Apps)
                .HasForeignKey(a => a.DeviceId).OnDelete(DeleteBehavior.Cascade);
            e.Property(a => a.AppId).HasMaxLength(200).IsRequired();
            e.Property(a => a.Label).HasMaxLength(200);
            e.HasIndex(a => new { a.DeviceId, a.AppId }).IsUnique();
        });

        b.Entity<Rule>(e =>
        {
            e.HasOne(r => r.Child).WithMany(c => c.Rules)
                .HasForeignKey(r => r.ChildId).OnDelete(DeleteBehavior.Cascade);
            e.Property(r => r.TargetAppId).HasMaxLength(200);
        });

        b.Entity<UsageReport>(e =>
        {
            e.HasOne(u => u.Child).WithMany(c => c.UsageReports)
                .HasForeignKey(u => u.ChildId).OnDelete(DeleteBehavior.Cascade);
            // İki cascade yolu SQL Server'da hataya yol açar; Device tarafı NoAction.
            e.HasOne(u => u.Device).WithMany()
                .HasForeignKey(u => u.DeviceId).OnDelete(DeleteBehavior.NoAction);
            e.Property(u => u.AppId).HasMaxLength(200).IsRequired();
            e.HasIndex(u => new { u.ChildId, u.Date, u.AppId });
        });

        b.Entity<PairingCode>(e =>
        {
            e.HasOne(p => p.Child).WithMany()
                .HasForeignKey(p => p.ChildId).OnDelete(DeleteBehavior.Cascade);
            e.Property(p => p.Code).HasMaxLength(12).IsRequired();
            // A code is unique among unused rows; expired ones are removed before reuse.
            e.HasIndex(p => p.Code).IsUnique().HasFilter("[UsedAt] IS NULL");
            // At most one unused code per child, also under concurrent requests.
            e.HasIndex(p => p.ChildId).IsUnique().HasFilter("[UsedAt] IS NULL");
            // Guards against redeeming the same code twice concurrently.
            e.Property(p => p.UsedAt).IsConcurrencyToken();
        });
    }
}
