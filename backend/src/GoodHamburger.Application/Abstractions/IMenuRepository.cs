using GoodHamburger.Domain.Menu;

namespace GoodHamburger.Application.Abstractions;

public interface IMenuRepository
{
    Task<IReadOnlyList<MenuItem>> ListAsync(CancellationToken ct);
    Task<MenuItem?> GetByCodeAsync(string code, CancellationToken ct);
    Task AddAsync(MenuItem item, CancellationToken ct);
    Task UpdateAsync(MenuItem item, CancellationToken ct);
    Task<bool> RemoveAsync(string code, CancellationToken ct);
}

