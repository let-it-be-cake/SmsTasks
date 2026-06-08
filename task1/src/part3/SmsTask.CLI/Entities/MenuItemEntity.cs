using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace SmsTask.CLI.Entities;

public class MenuItemEntity
{
    [Key]
    public long Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Article { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string Name { get; set; } = string.Empty;

    [Precision(18, 2)]
    public decimal Price { get; set; }

    public bool IsWeighted { get; set; }

    [MaxLength(2000)]
    public string? FullPath { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<OrderEntity> Orders { get; set; } = [];

    public virtual ICollection<BarcodeEntity> Barcodes { get; set; } = [];
}
