using SmsTask.CLI.DTOs;
using SmsTask.CLI.Entities;

namespace SmsTask.CLI.Mapping;

public static class MenuItemMapper
{
    public static MenuItemDto ToDto(this MenuItemEntity entity)
    {
        ArgumentNullException.ThrowIfNull(entity);

        return new MenuItemDto
        {
            Id = entity.Id,
            Name = entity.Name,
            Article = entity.Article,
            Price = entity.Price
        };
    }

    public static IEnumerable<MenuItemDto> ToDtos(this IEnumerable<MenuItemEntity> entities)
    {
        ArgumentNullException.ThrowIfNull(entities);

        return entities.Select(e => e.ToDto());
    }
}
