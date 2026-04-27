using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Application.Menu.Queries;

public sealed record ListMenuQuery();

public sealed class ListMenuHandler
{
    private readonly IMenuRepository _repo;
    public ListMenuHandler(IMenuRepository repo) => _repo = repo;

    public Task<IReadOnlyList<MenuItem>> HandleAsync(ListMenuQuery query, CancellationToken ct) =>
        _repo.ListAsync(ct);
}

