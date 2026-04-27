using GoodHamburger.Application.Abstractions;

namespace GoodHamburger.Application.Menu.Commands;

public sealed record RemoveMenuItemCommand(string Code);

public sealed class RemoveMenuItemHandler
{
    private readonly IMenuRepository _repo;
    public RemoveMenuItemHandler(IMenuRepository repo) => _repo = repo;

    public Task<bool> HandleAsync(RemoveMenuItemCommand command, CancellationToken ct) =>
        _repo.RemoveAsync((command.Code ?? string.Empty).Trim(), ct);
}

