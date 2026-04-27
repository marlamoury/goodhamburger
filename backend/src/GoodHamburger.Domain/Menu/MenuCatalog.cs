using GoodHamburger.Domain.Common;

namespace GoodHamburger.Domain.Menu;

public static class MenuCatalog
{
    public static readonly IReadOnlyList<MenuItem> Items =
    [
        // Sanduíches
        new MenuItem("X_BURGER", "X Burger", MenuItemType.Sandwich, 5.00m),
        new MenuItem("X_EGG", "X Egg", MenuItemType.Sandwich, 4.50m),
        new MenuItem("X_BACON", "X Bacon", MenuItemType.Sandwich, 7.00m),

        // Acompanhamentos
        new MenuItem("FRIES", "Batata frita", MenuItemType.Side, 2.00m),
        new MenuItem("SODA", "Refrigerante", MenuItemType.Drink, 2.50m),
    ];

    public static MenuItem GetByCode(string code)
    {
        var item = Items.FirstOrDefault(i => string.Equals(i.Code, code, StringComparison.OrdinalIgnoreCase));
        if (item is null)
            throw new DomainException($"Item '{code}' não existe no cardápio.");

        return item;
    }
}

