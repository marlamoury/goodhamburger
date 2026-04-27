using GoodHamburger.Application.Abstractions;

namespace GoodHamburger.Application.Discounts.Commands;

public sealed record RemoveDiscountRuleCommand(Guid Id);

public sealed class RemoveDiscountRuleHandler
{
    private readonly IDiscountRuleRepository _repo;
    public RemoveDiscountRuleHandler(IDiscountRuleRepository repo) => _repo = repo;

    public Task<bool> HandleAsync(RemoveDiscountRuleCommand command, CancellationToken ct) =>
        _repo.RemoveAsync(command.Id, ct);
}

