using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Menu;
using GoodHamburger.Infrastructure.Persistence.Ef.Models;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Persistence.Ef.Repositories;

public sealed class EfMenuRepository : IMenuRepository
{
    private readonly GoodHamburgerDbContext _db;

    public EfMenuRepository(GoodHamburgerDbContext db) => _db = db;

    public async Task<IReadOnlyList<MenuItem>> ListAsync(CancellationToken ct)
    {
        var rows = await _db.MenuItems.AsNoTracking()
            .OrderBy(x => x.Type).ThenBy(x => x.Price)
            .ToListAsync(ct);

        return rows.Select(ToDomain).ToArray();
    }

    public async Task<MenuItem?> GetByCodeAsync(string code, CancellationToken ct)
    {
        var norm = (code ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(norm)) return null;

        var row = await _db.MenuItems.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == norm, ct);

        return row is null ? null : ToDomain(row);
    }

    public async Task AddAsync(MenuItem item, CancellationToken ct)
    {
        _db.MenuItems.Add(ToRow(item));
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(MenuItem item, CancellationToken ct)
    {
        var existing = await _db.MenuItems.FirstOrDefaultAsync(x => x.Code == item.Code, ct);
        if (existing is null)
        {
            _db.MenuItems.Add(ToRow(item));
        }
        else
        {
            existing.Name = item.Name;
            existing.Type = item.Type;
            existing.Price = item.Price;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveAsync(string code, CancellationToken ct)
    {
        var norm = (code ?? string.Empty).Trim();
        var row = await _db.MenuItems.FirstOrDefaultAsync(x => x.Code == norm, ct);
        if (row is null) return false;

        _db.MenuItems.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static MenuItem ToDomain(MenuItemRow r) => new(r.Code, r.Name, r.Type, r.Price);
    private static MenuItemRow ToRow(MenuItem i) => new() { Code = i.Code, Name = i.Name, Type = i.Type, Price = i.Price };
}

