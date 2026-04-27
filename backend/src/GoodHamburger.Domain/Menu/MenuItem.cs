namespace GoodHamburger.Domain.Menu;

public sealed record MenuItem(
    string Code,
    string Name,
    MenuItemType Type,
    decimal Price
);

