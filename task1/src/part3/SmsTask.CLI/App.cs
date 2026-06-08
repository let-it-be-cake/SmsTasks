using SmsTask.CLI.Services.Abstractions;
using SmsTask.CLI.DTOs;

namespace SmsTask.CLI;

internal class App(IMenuService menuService)
{
    private IEnumerable<MenuItemDto> _menuItems = [];

    public async Task StartAsync()
    {
        var menuResult = await LoadMenuAsync();
        if (!menuResult)
            return;

        var order = await CreateOrderAsync();
        if (order != null)
        {
            var saveResult = await menuService.SendOrderAsync(order);
            if (!saveResult.IsSuccess)
                Console.WriteLine($"Error saving order: {saveResult.Message}");
        }
    }

    private async Task<bool> LoadMenuAsync()
    {
        Console.WriteLine("Loading menu from server...\n");

        try
        {
            _menuItems = await menuService.GetMenuListAsync();

            if (!_menuItems.Any())
            {
                Console.WriteLine("Menu is empty.");
                return false;
            }

            DisplayMenu();
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
            return false;
        }
    }

    private void DisplayMenu()
    {
        Console.WriteLine("Available dishes:");
        Console.WriteLine(new string('-', 60));

        foreach (var item in _menuItems)
        {
            Console.WriteLine($"{item.Name} – {item.Article} – {item.Price:F2}");
        }

        Console.WriteLine();
    }

    private async Task<OrderDto?> CreateOrderAsync()
    {
        Console.WriteLine("Enter order items (format: Code1:Quantity1;Code2:Quantity2;...)");
        Console.WriteLine("Example: DISH001:2;DISH002:1;DISH003:3");
        Console.WriteLine();

        while (true)
        {
            Console.WriteLine("Input:");
            var input = Console.ReadLine()?.Trim();

            if (string.IsNullOrEmpty(input))
            {
                Console.WriteLine("Input cannot be empty.\n");
                continue;
            }

            var validationResult = ValidateAndParseOrder(input);

            if (!validationResult.IsValid)
            {
                Console.WriteLine($"Invalid input: {validationResult.ErrorMessage}\n");
                continue;
            }

            var order = new OrderDto
            {
                Id = Guid.NewGuid(),
                MenuItems = validationResult.MenuItems
            };

            return order;
        }
    }

    private OrderValidationResult ValidateAndParseOrder(string input)
    {
        var items = input.Split(';', StringSplitOptions.RemoveEmptyEntries);

        if (items.Length == 0)
            return OrderValidationResult.Invalid("No items provided");

        var menuItems = new List<MenuItemDto>();
        var processedArticles = new HashSet<string>();

        foreach (var item in items)
        {
            var parts = item.Split(':', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != 2)
                return OrderValidationResult.Invalid($"Invalid format: '{item}'. Use Code:Quantity");

            var code = parts[0].Trim();
            var quantityStr = parts[1].Trim();

            if (!int.TryParse(quantityStr, out var quantity))
                return OrderValidationResult.Invalid($"Quantity for code '{code}' is not a valid integer");

            if (quantity <= 0)
                return OrderValidationResult.Invalid($"Quantity for code '{code}' must be greater than zero");

            var menuItem = _menuItems.FirstOrDefault(m => m.Article == code);
            if (menuItem == null)
                return OrderValidationResult.Invalid($"Code '{code}' not found in menu");

            if (processedArticles.Contains(code))
                return OrderValidationResult.Invalid($"Code '{code}' appears multiple times");

            processedArticles.Add(code);

            for (int i = 0; i < quantity; i++)
            {
                menuItems.Add(menuItem);
            }
        }

        return OrderValidationResult.Success(menuItems);
    }

    private class OrderValidationResult
    {
        public bool IsValid { get; set; }
        public string? ErrorMessage { get; set; }
        public List<MenuItemDto> MenuItems { get; set; } = [];

        public static OrderValidationResult Success(List<MenuItemDto> items) =>
            new() { IsValid = true, MenuItems = items };

        public static OrderValidationResult Invalid(string message) =>
            new() { IsValid = false, ErrorMessage = message };
    }
}
