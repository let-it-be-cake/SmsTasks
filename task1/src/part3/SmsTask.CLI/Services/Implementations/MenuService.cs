using Microsoft.Extensions.Configuration;
using SmsTask.CLI.DTOs;
using SmsTask.CLI.Entities;
using SmsTask.CLI.Mapping;
using SmsTask.CLI.Services.Abstractions;
using SmsTask.Configuration;
using SmsTask.Services;

namespace SmsTask.CLI.Services.Implementations;

internal class MenuService : IMenuService
{
    private readonly SmsServerClient _serverClient;
    private readonly IRestaurantRepository _restaurantRepository;

    public MenuService(IConfiguration configuration, IRestaurantRepository restaurantRepository)
    {
        _serverClient = new SmsServerClient(new Config
        {
            BaseUrl = configuration.GetValue<string>("BaseUrl") 
                ?? throw new InvalidOperationException("BaseUrl cannot be null or empty"),
            EndpointPath = configuration.GetValue<string>("EndpointPath")
                ?? throw new InvalidOperationException("EndpointPath cannot be null or empty"),
            Username = configuration.GetValue<string>("Username")
                ?? throw new InvalidOperationException("Username cannot be null or empty"),
            Password = configuration.GetValue<string>("Password")
                ?? throw new InvalidOperationException("Password cannot be null or empty"),
        });

        _restaurantRepository = restaurantRepository;
    }

    public async Task<IEnumerable<MenuItemDto>> GetMenuListAsync(CancellationToken token = default)
    {
        var menu = await _serverClient.GetMenuAsync(includePrice: true);

        ArgumentNullException.ThrowIfNull(nameof(menu));

        var menuItem = menu.Select(dish => new MenuItemEntity
        {
            Article = dish.Article ?? string.Empty,
            Name = dish.Name ?? string.Empty,
            Price = dish.Price,
            IsWeighted = dish.IsWeighted,
            FullPath = dish.FullPath,

            Barcodes = dish.Barcodes
                .Select(b => new BarcodeEntity
                {
                    Barcode = b
                }).ToList()
        });

        var saveMenuTasks = menuItem.Select(mi => _restaurantRepository.SaveMenuItemAsync(mi, token));

        await Task.WhenAll(saveMenuTasks);

        return menuItem.ToDtos();
    }

    public async Task<OperationResult<OrderDto>> SendOrderAsync(OrderDto order, CancellationToken token = default)
    {
        try
        {
            ArgumentNullException.ThrowIfNull(order);

            var orderEntity = order.ToEntity();

            await _serverClient.SendOrderAsync(new Models.Order
            {
                OrderId = order.Id,
                MenuItems = order.MenuItems.Select(mi => new Models.OrderItem
                {
                    Id = mi.Id,
                    Quantity = mi.Quantity,
                }).ToList(),
            });

            await _restaurantRepository.SaveOrderAsync(orderEntity, token);

            return OperationResult<OrderDto>.Success(order, "Order saved successfully");
        }
        catch (ArgumentNullException ex)
        {
            return OperationResult<OrderDto>.Failure($"Invalid order: {ex.Message}");
        }
        catch (Exception ex)
        {
            return OperationResult<OrderDto>.Failure($"Failed to save order: {ex.Message}", [ex.Message]);
        }
    }
}
