namespace GoodHamburger.Application.Discounts.Dtos;

public sealed record UpsertDiscountRuleRequest(
    bool RequiresSandwich,
    bool RequiresSide,
    bool RequiresDrink,
    decimal Percentage
);

