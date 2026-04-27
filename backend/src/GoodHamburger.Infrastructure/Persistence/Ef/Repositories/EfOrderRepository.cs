using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Menu;
using GoodHamburger.Domain.Orders;
using GoodHamburger.Infrastructure.Persistence.Ef.Models;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Persistence.Ef.Repositories;

public sealed class EfOrderRepository : IOrderRepository
{
    private readonly GoodHamburgerDbContext _db;

    public EfOrderRepository(GoodHamburgerDbContext db) => _db = db;

    public async Task<IReadOnlyList<Order>> ListAsync(CancellationToken ct)
    {
        var rows = await _db.Orders.AsNoTracking()
            .Include(x => x.Items)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync(ct);

        return rows.Select(ToDomain).ToArray();
    }

    public async Task<Order?> GetAsync(OrderId id, CancellationToken ct)
    {
        var row = await _db.Orders.AsNoTracking()
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id.Value, ct);

        return row is null ? null : ToDomain(row);
    }

    public async Task AddAsync(Order order, CancellationToken ct)
    {
        var row = new OrderRow
        {
            Id = order.Id.Value,
            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,
            Items = order.Items.Select(ToRow).ToList()
        };

        _db.Orders.Add(row);
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Order order, CancellationToken ct)
    {
        var row = await _db.Orders
            .Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == order.Id.Value, ct);

        if (row is null)
        {
            await AddAsync(order, ct);
            return;
        }

        row.UpdatedAt = order.UpdatedAt;

        // replace items
        _db.OrderItems.RemoveRange(row.Items);
        row.Items = order.Items.Select(ToRow).ToList();

        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveAsync(OrderId id, CancellationToken ct)
    {
        var row = await _db.Orders.FirstOrDefaultAsync(x => x.Id == id.Value, ct);
        if (row is null) return false;

        _db.Orders.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static Order ToDomain(OrderRow row)
    {
        var items = row.Items.Select(i => new MenuItem(i.Code, i.Name, i.Type, i.Price)).ToArray();
        var order = new Order(new OrderId(row.Id), items, row.CreatedAt);
        order.ReplaceItems(items, row.UpdatedAt);
        return order;
    }

    private static OrderItemRow ToRow(MenuItem item) =>
        new()
        {
            Code = item.Code,
            Name = item.Name,
            Type = item.Type,
            Price = item.Price
        };
}

