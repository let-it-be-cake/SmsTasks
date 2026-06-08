using System.ComponentModel.DataAnnotations;

namespace SmsTask.CLI.Entities;

public class OrderEntity
{
    [Key]
    public Guid Id { get; set; }

    public ICollection<MenuItemEntity> MenuItems { get; set; } = [];
}
