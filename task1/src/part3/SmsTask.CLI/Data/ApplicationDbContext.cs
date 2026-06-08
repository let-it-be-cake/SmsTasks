using Microsoft.EntityFrameworkCore;
using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<MenuItemEntity> MenuItems { get; set; }
    public DbSet<OrderEntity> Orders { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderEntity>()
            .HasMany(o => o.MenuItems)
            .WithMany(m => m.Orders);

        modelBuilder.Entity<MenuItemEntity>()
            .HasMany(m => m.Barcodes)
            .WithOne(b => b.MenuItem)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
