using GoodHamburger.Application.Abstractions;
using GoodHamburger.Application.Orders.Dtos;
using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Orders.Queries;

public sealed record GetOrderByIdQuery(Guid Id);

public sealed class GetOrderByIdHandler
{
    private readonly IOrderRepository _repo;
    private readonly OrderPricingService _pricing;

    public GetOrderByIdHandler(IOrderRepository repo, OrderPricingService pricing)
    {
        _repo = repo;
        _pricing = pricing;
    }

    public async Task<OrderDto> HandleAsync(GetOrderByIdQuery query, CancellationToken ct)
    {
        var order = await _repo.GetAsync(new OrderId(query.Id), ct);
        if (order is null) throw new DomainException("Pedido não encontrado.");
        var (_, discount, _) = await _pricing.PriceAsync(order, ct);
        return OrderDto.FromDomain(order, discount);
    }
}

