namespace GoodHamburger.Frontend.Models;

public enum MenuItemType
{
    Sandwich = 1,
    Side = 2,
    Drink = 3
}

public sealed record MenuItem(string Code, string Name, MenuItemType Type, decimal Price);

public sealed record DiscountRule(
    Guid Id,
    bool RequiresSandwich,
    bool RequiresSide,
    bool RequiresDrink,
    decimal Percentage
);

public sealed record UpsertDiscountRuleRequest(
    bool RequiresSandwich,
    bool RequiresSide,
    bool RequiresDrink,
    decimal Percentage
);

public sealed record UpsertMenuItemRequest(string Code, string Name, MenuItemType Type, decimal Price);

public sealed record OrderItemDto(string Code, string Name, MenuItemType Type, decimal Price);

public sealed record OrderDto(
    Guid Id,
    IReadOnlyList<OrderItemDto> Items,
    decimal Subtotal,
    decimal DiscountPercentage,
    decimal DiscountAmount,
    decimal Total,
    DateTimeOffset CreatedAt,
    DateTimeOffset UpdatedAt
);

public sealed record CreateOrderRequest(IReadOnlyList<string> Items);
public sealed record UpdateOrderRequest(IReadOnlyList<string> Items);

