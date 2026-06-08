using SmsTask.CLI.DTOs;

namespace SmsTask.CLI.Services.Abstractions;

public interface IMenuService
{
    Task<IEnumerable<MenuItemDto>> GetMenuListAsync(CancellationToken token = default);

    Task<OperationResult<OrderDto>> SendOrderAsync(OrderDto order, CancellationToken token = default);
}
