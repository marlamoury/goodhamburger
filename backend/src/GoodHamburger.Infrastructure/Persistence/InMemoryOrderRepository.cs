using System.Collections.Concurrent;
using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Infrastructure.Persistence;

public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<Guid, Order> _db = new();

    public Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<Order>>(_db.Values.OrderByDescending(o => o.CreatedAt).ToArray());

    public Task<Order?> GetAsync(OrderId id, CancellationToken ct)
    {
        _db.TryGetValue(id.Value, out var order);
        return Task.FromResult(order);
    }

    public Task AddAsync(Order order, CancellationToken ct)
    {
        if (!_db.TryAdd(order.Id.Value, order))
            throw new InvalidOperationException("Não foi possível criar o pedido (colisão de identificador).");
        return Task.CompletedTask;
    }

    public Task UpdateAsync(Order order, CancellationToken ct)
    {
        _db[order.Id.Value] = order;
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(OrderId id, CancellationToken ct) =>
        Task.FromResult(_db.TryRemove(id.Value, out _));
}

