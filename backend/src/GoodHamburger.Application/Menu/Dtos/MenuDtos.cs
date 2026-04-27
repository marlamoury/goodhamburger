using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Application.Menu.Dtos;

public sealed record UpsertMenuItemRequest(string Code, string Name, MenuItemType Type, decimal Price);

