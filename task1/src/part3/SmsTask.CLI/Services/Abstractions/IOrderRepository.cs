using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Services.Abstractions;

internal interface IRestaurantRepository
{
    Task SaveMenuItemAsync(MenuItemEntity menu, CancellationToken cancellationToken = default);

    Task SaveOrderAsync(OrderEntity orderEntity, CancellationToken cancellationToken = default);
}
