using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Infrastructure.Persistence.Ef.Models;

public sealed class MenuItemRow
{
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public MenuItemType Type { get; set; }
    public decimal Price { get; set; }
}

public sealed class OrderRow
{
    public Guid Id { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public List<OrderItemRow> Items { get; set; } = new();
}

public sealed class OrderItemRow
{
    public long Id { get; set; }
    public Guid OrderId { get; set; }
    public string Code { get; set; } = default!;
    public string Name { get; set; } = default!;
    public MenuItemType Type { get; set; }
    public decimal Price { get; set; }
}

public sealed class DiscountRuleRow
{
    public Guid Id { get; set; }
    public bool RequiresSandwich { get; set; }
    public bool RequiresSide { get; set; }
    public bool RequiresDrink { get; set; }
    public decimal Percentage { get; set; }
}

