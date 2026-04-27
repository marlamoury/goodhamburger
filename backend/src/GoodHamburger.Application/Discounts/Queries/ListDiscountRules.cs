using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Discounts;

namespace GoodHamburger.Application.Discounts.Queries;

public sealed record ListDiscountRulesQuery();

public sealed class ListDiscountRulesHandler
{
    private readonly IDiscountRuleRepository _repo;
    public ListDiscountRulesHandler(IDiscountRuleRepository repo) => _repo = repo;

    public Task<IReadOnlyList<DiscountRule>> HandleAsync(ListDiscountRulesQuery query, CancellationToken ct) =>
        _repo.ListAsync(ct);
}

