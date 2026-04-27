namespace GoodHamburger.Domain.Discounts;

public sealed record DiscountRule(
    Guid Id,
    bool RequiresSandwich,
    bool RequiresSide,
    bool RequiresDrink,
    decimal Percentage
);

