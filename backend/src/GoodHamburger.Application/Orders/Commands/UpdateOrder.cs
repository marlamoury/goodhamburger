using GoodHamburger.Application.Abstractions;
using GoodHamburger.Application.Orders.Dtos;
using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Menu;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Orders.Commands;

public sealed record UpdateOrderCommand(Guid Id, IReadOnlyList<string> Items);

public sealed class UpdateOrderHandler
{
    private readonly IOrderRepository _repo;
    private readonly IClock _clock;
    private readonly IMenuRepository _menu;
    private readonly OrderPricingService _pricing;

    public UpdateOrderHandler(IOrderRepository repo, IClock clock, IMenuRepository menu, OrderPricingService pricing)
    {
        _repo = repo;
        _clock = clock;
        _menu = menu;
        _pricing = pricing;
    }

    public async Task<OrderDto> HandleAsync(UpdateOrderCommand command, CancellationToken ct)
    {
        var order = await _repo.GetAsync(new OrderId(command.Id), ct);
        if (order is null) throw new DomainException("Pedido não encontrado.");

        var items = await NormalizeAndMapAsync(command.Items, ct);
        order.ReplaceItems(items, _clock.UtcNow);
        await _repo.UpdateAsync(order, ct);
        var (_, discount, _) = await _pricing.PriceAsync(order, ct);
        return OrderDto.FromDomain(order, discount);
    }

    private async Task<IReadOnlyList<MenuItem>> NormalizeAndMapAsync(IReadOnlyList<string>? codes, CancellationToken ct)
    {
        var trimmed = (codes ?? Array.Empty<string>())
            .Select(c => (c ?? string.Empty).Trim())
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .ToArray();

        if (trimmed.Length == 0) throw new DomainException("Pedido inválido: informe pelo menos 1 item.");

        var items = new List<MenuItem>(trimmed.Length);
        foreach (var code in trimmed)
        {
            var item = await _menu.GetByCodeAsync(code, ct);
            if (item is null) throw new DomainException($"Item '{code}' não existe no cardápio.");
            items.Add(item);
        }
        return items;
    }
}

