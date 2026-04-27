using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Discounts;
using GoodHamburger.Infrastructure.Persistence.Ef.Models;
using Microsoft.EntityFrameworkCore;

namespace GoodHamburger.Infrastructure.Persistence.Ef.Repositories;

public sealed class EfDiscountRuleRepository : IDiscountRuleRepository
{
    private readonly GoodHamburgerDbContext _db;
    public EfDiscountRuleRepository(GoodHamburgerDbContext db) => _db = db;

    public async Task<IReadOnlyList<DiscountRule>> ListAsync(CancellationToken ct)
    {
        var rows = await _db.DiscountRules.AsNoTracking()
            .OrderByDescending(x => x.Percentage)
            .ToListAsync(ct);
        return rows.Select(ToDomain).ToArray();
    }

    public async Task<DiscountRule?> GetAsync(Guid id, CancellationToken ct)
    {
        var row = await _db.DiscountRules.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);
        return row is null ? null : ToDomain(row);
    }

    public async Task AddAsync(DiscountRule rule, CancellationToken ct)
    {
        _db.DiscountRules.Add(ToRow(rule));
        await _db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DiscountRule rule, CancellationToken ct)
    {
        var existing = await _db.DiscountRules.FirstOrDefaultAsync(x => x.Id == rule.Id, ct);
        if (existing is null)
        {
            _db.DiscountRules.Add(ToRow(rule));
        }
        else
        {
            existing.RequiresSandwich = rule.RequiresSandwich;
            existing.RequiresSide = rule.RequiresSide;
            existing.RequiresDrink = rule.RequiresDrink;
            existing.Percentage = rule.Percentage;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> RemoveAsync(Guid id, CancellationToken ct)
    {
        var row = await _db.DiscountRules.FirstOrDefaultAsync(x => x.Id == id, ct);
        if (row is null) return false;
        _db.DiscountRules.Remove(row);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    private static DiscountRule ToDomain(DiscountRuleRow r) =>
        new(r.Id, r.RequiresSandwich, r.RequiresSide, r.RequiresDrink, r.Percentage);

    private static DiscountRuleRow ToRow(DiscountRule r) =>
        new()
        {
            Id = r.Id,
            RequiresSandwich = r.RequiresSandwich,
            RequiresSide = r.RequiresSide,
            RequiresDrink = r.RequiresDrink,
            Percentage = r.Percentage
        };
}

