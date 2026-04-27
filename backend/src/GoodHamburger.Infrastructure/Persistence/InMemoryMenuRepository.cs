using System.Collections.Concurrent;
using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Infrastructure.Persistence;

public sealed class InMemoryMenuRepository : IMenuRepository
{
    private readonly ConcurrentDictionary<string, MenuItem> _db = new(StringComparer.OrdinalIgnoreCase);

    public InMemoryMenuRepository()
    {
        SeedIfEmpty();
    }

    public Task<IReadOnlyList<MenuItem>> ListAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<MenuItem>>(_db.Values.OrderBy(i => i.Type).ThenBy(i => i.Price).ToArray());

    public Task<MenuItem?> GetByCodeAsync(string code, CancellationToken ct)
    {
        _db.TryGetValue(code, out var item);
        return Task.FromResult(item);
    }

    public Task AddAsync(MenuItem item, CancellationToken ct)
    {
        _db[item.Code] = item;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(MenuItem item, CancellationToken ct)
    {
        _db[item.Code] = item;
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(string code, CancellationToken ct) =>
        Task.FromResult(_db.TryRemove(code, out _));

    private void SeedIfEmpty()
    {
        if (_db.Count > 0) return;

        var seed = new[]
        {
            new MenuItem("X_BURGER", "X Burger", MenuItemType.Sandwich, 5.00m),
            new MenuItem("X_EGG", "X Egg", MenuItemType.Sandwich, 4.50m),
            new MenuItem("X_BACON", "X Bacon", MenuItemType.Sandwich, 7.00m),
            new MenuItem("FRIES", "Batata frita", MenuItemType.Side, 2.00m),
            new MenuItem("SODA", "Refrigerante", MenuItemType.Drink, 2.50m),
        };

        foreach (var i in seed) _db[i.Code] = i;
    }
}

