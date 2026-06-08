using Microsoft.EntityFrameworkCore;
using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Data;

public class SmsDbContext : DbContext
{
    private readonly string _connectionString;

    public SmsDbContext(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseNpgsql(_connectionString);
        }
    }

    public DbSet<MenuItemEntity> MenuItems { get; set; }
    public DbSet<BarcodeEntity> Barcodes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<MenuItemEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Article)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(500);

            entity.Property(e => e.Price)
                .HasPrecision(10, 2);

            entity.Property(e => e.FullPath)
                .HasMaxLength(500);

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Create index on Article
            entity.HasIndex(e => e.Article);
            
            // Configure relationship with Barcodes
            entity.HasMany(e => e.Barcodes)
                .WithOne(b => b.MenuItem)
                .HasForeignKey(b => b.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);
            
            entity.ToTable("menu_items");
        });

        // Configure BarcodeEntity
        modelBuilder.Entity<BarcodeEntity>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Barcode)
                .IsRequired()
                .HasMaxLength(255);
            
            entity.ToTable("barcodes");
        });
    }
}
