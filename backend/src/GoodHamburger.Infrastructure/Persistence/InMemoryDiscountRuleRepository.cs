using System.Collections.Concurrent;
using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Discounts;

namespace GoodHamburger.Infrastructure.Persistence;

public sealed class InMemoryDiscountRuleRepository : IDiscountRuleRepository
{
    private readonly ConcurrentDictionary<Guid, DiscountRule> _db = new();

    public InMemoryDiscountRuleRepository()
    {
        SeedIfEmpty();
    }

    public Task<IReadOnlyList<DiscountRule>> ListAsync(CancellationToken ct) =>
        Task.FromResult<IReadOnlyList<DiscountRule>>(_db.Values.OrderByDescending(r => r.Percentage).ToArray());

    public Task<DiscountRule?> GetAsync(Guid id, CancellationToken ct)
    {
        _db.TryGetValue(id, out var rule);
        return Task.FromResult(rule);
    }

    public Task AddAsync(DiscountRule rule, CancellationToken ct)
    {
        _db[rule.Id] = rule;
        return Task.CompletedTask;
    }

    public Task UpdateAsync(DiscountRule rule, CancellationToken ct)
    {
        _db[rule.Id] = rule;
        return Task.CompletedTask;
    }

    public Task<bool> RemoveAsync(Guid id, CancellationToken ct) =>
        Task.FromResult(_db.TryRemove(id, out _));

    private void SeedIfEmpty()
    {
        if (_db.Count > 0) return;
        foreach (var r in DiscountPolicy.DefaultRules) _db[r.Id] = r;
    }
}

