using Microsoft.EntityFrameworkCore;
using SmsTask.CLI.Data;
using SmsTask.CLI.Entities;
using SmsTask.CLI.Services.Abstractions;

namespace SmsTask.CLI.Services.Repository;

internal class RestaurantRepository(ApplicationDbContext dbContext) : IRestaurantRepository
{
    private readonly ApplicationDbContext _dbContext = dbContext;

    public async Task SaveMenuItemAsync(MenuItemEntity menu, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(menu);

        _dbContext.MenuItems?.Add(menu);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task SaveOrderAsync(OrderEntity orderEntity, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(orderEntity);

        _dbContext.Orders?.Add(orderEntity);

        var menuItemsTasks = orderEntity.MenuItems
            .Select(mi => _dbContext.MenuItems.FirstAsync(o => o.Id == mi.Id, cancellationToken));
        var menuItems = await Task.WhenAll(menuItemsTasks);

        foreach (var menuItem in menuItems)
        {
            menuItem.Orders.Add(orderEntity);
        }

        _dbContext.MenuItems.UpdateRange(menuItems);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }
}
