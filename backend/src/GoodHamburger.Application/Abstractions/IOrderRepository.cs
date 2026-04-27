using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Abstractions;

public interface IOrderRepository
{
    Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct);
    Task<Order?> GetAsync(OrderId id, CancellationToken ct);
    Task AddAsync(Order order, CancellationToken ct);
    Task UpdateAsync(Order order, CancellationToken ct);
    Task<bool> RemoveAsync(OrderId id, CancellationToken ct);
}

