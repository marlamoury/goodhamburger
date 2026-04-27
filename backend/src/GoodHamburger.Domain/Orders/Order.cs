using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Domain.Orders;

public sealed class Order
{
    private readonly List<MenuItem> _items;

    public OrderId Id { get; }
    public IReadOnlyList<MenuItem> Items => _items;
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public Order(OrderId id, IEnumerable<MenuItem> items, DateTimeOffset now)
    {
        Id = id;
        CreatedAt = now;
        UpdatedAt = now;
        _items = items?.ToList() ?? throw new DomainException("Pedido inválido: itens ausentes.");
        ValidateInvariants(_items);
    }

    public void ReplaceItems(IEnumerable<MenuItem> items, DateTimeOffset now)
    {
        var list = items?.ToList() ?? throw new DomainException("Pedido inválido: itens ausentes.");
        ValidateInvariants(list);
        _items.Clear();
        _items.AddRange(list);
        UpdatedAt = now;
    }

    public decimal Subtotal => _items.Sum(i => i.Price);

    private static void ValidateInvariants(IReadOnlyList<MenuItem> items)
    {
        if (items.Count == 0)
            throw new DomainException("Pedido inválido: informe pelo menos 1 item.");

        var sandwichCount = items.Count(i => i.Type == MenuItemType.Sandwich);
        var sideCount = items.Count(i => i.Type == MenuItemType.Side);
        var drinkCount = items.Count(i => i.Type == MenuItemType.Drink);

        if (sandwichCount != 1)
            throw new DomainException("Pedido inválido: é obrigatório informar exatamente 1 sanduíche.");

        if (sideCount > 1)
            throw new DomainException("Pedido inválido: só é permitido 1 batata por pedido (itens duplicados).");

        if (drinkCount > 1)
            throw new DomainException("Pedido inválido: só é permitido 1 refrigerante por pedido (itens duplicados).");

        var duplicateCodes = items
            .GroupBy(i => i.Code, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToArray();

        if (duplicateCodes.Length > 0)
            throw new DomainException($"Pedido inválido: item(ns) duplicado(s): {string.Join(", ", duplicateCodes)}.");
    }
}

