using GoodHamburger.Domain.Menu;
using GoodHamburger.Domain.Discounts;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Orders.Dtos;

public sealed record CreateOrderRequest(IReadOnlyList<string> Items);
public sealed record UpdateOrderRequest(IReadOnlyList<string> Items);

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
)
{
    public static OrderDto FromDomain(Order order, DiscountResult discount) =>
        new(
            order.Id.Value,
            order.Items.Select(i => new OrderItemDto(i.Code, i.Name, i.Type, i.Price)).ToArray(),
            order.Subtotal,
            discount.Percentage,
            discount.Amount,
            order.Subtotal - discount.Amount,
            order.CreatedAt,
            order.UpdatedAt
        );
}

