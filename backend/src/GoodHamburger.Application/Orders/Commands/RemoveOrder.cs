using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Orders.Commands;

public sealed record RemoveOrderCommand(Guid Id);

public sealed class RemoveOrderHandler
{
    private readonly IOrderRepository _repo;

    public RemoveOrderHandler(IOrderRepository repo) => _repo = repo;

    public Task<bool> HandleAsync(RemoveOrderCommand command, CancellationToken ct) =>
        _repo.RemoveAsync(new OrderId(command.Id), ct);
}

