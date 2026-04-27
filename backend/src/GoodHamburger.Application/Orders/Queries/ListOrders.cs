using GoodHamburger.Application.Abstractions;
using GoodHamburger.Application.Orders.Dtos;

namespace GoodHamburger.Application.Orders.Queries;

public sealed record ListOrdersQuery();

public sealed class ListOrdersHandler
{
    private readonly IOrderRepository _repo;
    private readonly OrderPricingService _pricing;

    public ListOrdersHandler(IOrderRepository repo, OrderPricingService pricing)
    {
        _repo = repo;
        _pricing = pricing;
    }

    public async Task<IReadOnlyList<OrderDto>> HandleAsync(ListOrdersQuery query, CancellationToken ct)
    {
        var orders = await _repo.ListAsync(ct);
        var dtos = new List<OrderDto>(orders.Count);
        foreach (var order in orders)
        {
            var (_, discount, _) = await _pricing.PriceAsync(order, ct);
            dtos.Add(OrderDto.FromDomain(order, discount));
        }
        return dtos;
    }
}

