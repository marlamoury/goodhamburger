using GoodHamburger.Application.Abstractions;
using GoodHamburger.Application.Menu.Dtos;
using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Application.Menu.Commands;

public sealed record UpsertMenuItemCommand(UpsertMenuItemRequest Item);

public sealed class UpsertMenuItemHandler
{
    private readonly IMenuRepository _repo;

    public UpsertMenuItemHandler(IMenuRepository repo) => _repo = repo;

    public async Task<MenuItem> HandleAsync(UpsertMenuItemCommand command, CancellationToken ct)
    {
        if (command.Item is null) throw new DomainException("Item inválido.");
        var code = (command.Item.Code ?? string.Empty).Trim();
        var name = (command.Item.Name ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(code)) throw new DomainException("Código é obrigatório.");
        if (string.IsNullOrWhiteSpace(name)) throw new DomainException("Nome é obrigatório.");
        if (command.Item.Price <= 0) throw new DomainException("Preço deve ser maior que zero.");

        var item = new MenuItem(code.ToUpperInvariant(), name, command.Item.Type, command.Item.Price);
        var existing = await _repo.GetByCodeAsync(item.Code, ct);
        if (existing is null) await _repo.AddAsync(item, ct);
        else await _repo.UpdateAsync(item, ct);

        return item;
    }
}

