namespace GoodHamburger.Domain.Discounts;

public static class DiscountPolicy
{
    public static readonly IReadOnlyList<DiscountRule> DefaultRules =
    [
        new DiscountRule(Guid.Parse("11111111-1111-1111-1111-111111111111"), RequiresSandwich: true, RequiresSide: true, RequiresDrink: true, Percentage: 0.20m),
        new DiscountRule(Guid.Parse("22222222-2222-2222-2222-222222222222"), RequiresSandwich: true, RequiresSide: false, RequiresDrink: true, Percentage: 0.15m),
        new DiscountRule(Guid.Parse("33333333-3333-3333-3333-333333333333"), RequiresSandwich: true, RequiresSide: true, RequiresDrink: false, Percentage: 0.10m),
    ];
}

