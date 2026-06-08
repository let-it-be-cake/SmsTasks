using Microsoft.EntityFrameworkCore;
using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Services.Repository;

internal class AppDbContext : DbContext
{
    public DbSet<BarcodeEntity> Barcodes { get; set; }

    public DbSet<MenuItemEntity> MenuItems { get; set; }

    public DbSet<OrderEntity> Orders { get; set; }
    
    public AppDbContext(DbContextOptions options) : base(options)
    {
        Database.EnsureCreated();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<OrderEntity>()
            .HasMany(o => o.MenuItems)
            .WithMany(m => m.Orders);

        modelBuilder.Entity<MenuItemEntity>()
            .Property(p => p.CreatedAt)
            .HasDefaultValueSql("now()");
    }
}
