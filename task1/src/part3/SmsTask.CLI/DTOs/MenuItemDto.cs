namespace SmsTask.CLI.DTOs;

public class MenuItemDto
{
    public long Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Article { get; set; } = string.Empty;

    public decimal Quantity { get; set; }

    public decimal Price { get; set; }
}
