using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Domain.Discounts;

public static class DiscountEngine
{
    public static DiscountResult Calculate(IReadOnlyCollection<MenuItem> items, IReadOnlyCollection<DiscountRule> rules)
    {
        var hasSandwich = items.Any(i => i.Type == MenuItemType.Sandwich);
        var hasSide = items.Any(i => i.Type == MenuItemType.Side);
        var hasDrink = items.Any(i => i.Type == MenuItemType.Drink);

        var applicable = rules
            .Where(r =>
                (!r.RequiresSandwich || hasSandwich) &&
                (!r.RequiresSide || hasSide) &&
                (!r.RequiresDrink || hasDrink))
            .OrderByDescending(r => r.Percentage)
            .FirstOrDefault();

        var percentage = applicable?.Percentage ?? 0m;
        var subtotal = items.Sum(i => i.Price);
        var amount = Math.Round(subtotal * percentage, 2, MidpointRounding.AwayFromZero);
        return new DiscountResult(percentage, amount);
    }
}

