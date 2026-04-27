using GoodHamburger.Application.Abstractions;
using GoodHamburger.Application.Discounts.Dtos;
using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Discounts;

namespace GoodHamburger.Application.Discounts.Commands;

public sealed record UpsertDiscountRuleCommand(Guid Id, UpsertDiscountRuleRequest Rule);

public sealed class UpsertDiscountRuleHandler
{
    private readonly IDiscountRuleRepository _repo;

    public UpsertDiscountRuleHandler(IDiscountRuleRepository repo) => _repo = repo;

    public async Task<DiscountRule> HandleAsync(UpsertDiscountRuleCommand command, CancellationToken ct)
    {
        if (command.Rule is null) throw new DomainException("Regra inválida.");
        if (command.Rule.Percentage < 0 || command.Rule.Percentage > 1)
            throw new DomainException("Percentual deve estar entre 0 e 1 (ex.: 0.20).");

        if (!command.Rule.RequiresSandwich && !command.Rule.RequiresSide && !command.Rule.RequiresDrink)
            throw new DomainException("Regra inválida: selecione pelo menos um requisito.");

        var rule = new DiscountRule(
            command.Id == Guid.Empty ? Guid.NewGuid() : command.Id,
            command.Rule.RequiresSandwich,
            command.Rule.RequiresSide,
            command.Rule.RequiresDrink,
            command.Rule.Percentage
        );

        var existing = await _repo.GetAsync(rule.Id, ct);
        if (existing is null) await _repo.AddAsync(rule, ct);
        else await _repo.UpdateAsync(rule, ct);

        return rule;
    }
}

