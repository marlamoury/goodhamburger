using GoodHamburger.Domain.Discounts;

namespace GoodHamburger.Application.Abstractions;

public interface IDiscountRuleRepository
{
    Task<IReadOnlyList<DiscountRule>> ListAsync(CancellationToken ct);
    Task<DiscountRule?> GetAsync(Guid id, CancellationToken ct);
    Task AddAsync(DiscountRule rule, CancellationToken ct);
    Task UpdateAsync(DiscountRule rule, CancellationToken ct);
    Task<bool> RemoveAsync(Guid id, CancellationToken ct);
}

