using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmsTask.CLI.Entities;

public class BarcodeEntity
{
    [Key]
    public long Id { get; set; }

    [ForeignKey(nameof(MenuItem))]
    public long MenuItemId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Barcode { get; set; } = string.Empty;

    public virtual MenuItemEntity MenuItem { get; set; } = null!;
}
