using SmsTask.CLI.DTOs;
using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Mapping;

public static class OrderMapper
{
    public static OrderEntity ToEntity(this OrderDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        return new OrderEntity
        {
            Id = dto.Id,
            MenuItems = []
        };
    }
}
