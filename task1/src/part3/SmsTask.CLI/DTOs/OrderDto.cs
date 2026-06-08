namespace SmsTask.CLI.DTOs;

public class OrderDto
{
    public Guid Id {  get; set; }

    public ICollection<MenuItemDto> MenuItems { get; set; }
}