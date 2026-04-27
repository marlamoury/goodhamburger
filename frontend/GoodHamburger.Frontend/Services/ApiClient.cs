using System.Net.Http.Json;
using GoodHamburger.Frontend.Models;

namespace GoodHamburger.Frontend.Services;

public sealed class ApiClient
{
    private readonly HttpClient _http;

    public ApiClient(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<MenuItem>> GetMenuAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<IReadOnlyList<MenuItem>>("menu", ct) ?? Array.Empty<MenuItem>();

    public async Task<(MenuItem? item, string? error)> UpsertMenuItemAsync(string code, UpsertMenuItemRequest request, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"menu/{code}", request, ct);
        if (res.IsSuccessStatusCode)
            return (await res.Content.ReadFromJsonAsync<MenuItem>(cancellationToken: ct), null);
        return (null, await ReadErrorAsync(res, ct));
    }

    public async Task<string?> DeleteMenuItemAsync(string code, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"menu/{code}", ct);
        if (res.IsSuccessStatusCode) return null;
        return await ReadErrorAsync(res, ct);
    }

    public async Task<IReadOnlyList<DiscountRule>> ListDiscountRulesAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<IReadOnlyList<DiscountRule>>("discount-rules", ct) ?? Array.Empty<DiscountRule>();

    public async Task<(DiscountRule? rule, string? error)> CreateDiscountRuleAsync(UpsertDiscountRuleRequest request, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("discount-rules", request, ct);
        if (res.IsSuccessStatusCode)
            return (await res.Content.ReadFromJsonAsync<DiscountRule>(cancellationToken: ct), null);
        return (null, await ReadErrorAsync(res, ct));
    }

    public async Task<(DiscountRule? rule, string? error)> UpdateDiscountRuleAsync(Guid id, UpsertDiscountRuleRequest request, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"discount-rules/{id}", request, ct);
        if (res.IsSuccessStatusCode)
            return (await res.Content.ReadFromJsonAsync<DiscountRule>(cancellationToken: ct), null);
        return (null, await ReadErrorAsync(res, ct));
    }

    public async Task<string?> DeleteDiscountRuleAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"discount-rules/{id}", ct);
        if (res.IsSuccessStatusCode) return null;
        return await ReadErrorAsync(res, ct);
    }

    public async Task<IReadOnlyList<OrderDto>> ListOrdersAsync(CancellationToken ct = default)
        => await _http.GetFromJsonAsync<IReadOnlyList<OrderDto>>("orders", ct) ?? Array.Empty<OrderDto>();

    public async Task<OrderDto?> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _http.GetAsync($"orders/{id}", ct);
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) return null;
        res.EnsureSuccessStatusCode();
        return await res.Content.ReadFromJsonAsync<OrderDto>(cancellationToken: ct);
    }

    public async Task<(OrderDto? order, string? error)> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var res = await _http.PostAsJsonAsync("orders", request, ct);
        if (res.IsSuccessStatusCode)
            return (await res.Content.ReadFromJsonAsync<OrderDto>(cancellationToken: ct), null);

        return (null, await ReadErrorAsync(res, ct));
    }

    public async Task<(OrderDto? order, string? error)> UpdateOrderAsync(Guid id, UpdateOrderRequest request, CancellationToken ct = default)
    {
        var res = await _http.PutAsJsonAsync($"orders/{id}", request, ct);
        if (res.IsSuccessStatusCode)
            return (await res.Content.ReadFromJsonAsync<OrderDto>(cancellationToken: ct), null);

        return (null, await ReadErrorAsync(res, ct));
    }

    public async Task<string?> DeleteOrderAsync(Guid id, CancellationToken ct = default)
    {
        var res = await _http.DeleteAsync($"orders/{id}", ct);
        if (res.IsSuccessStatusCode) return null;
        return await ReadErrorAsync(res, ct);
    }

    private static async Task<string?> ReadErrorAsync(HttpResponseMessage res, CancellationToken ct)
    {
        try
        {
            var pd = await res.Content.ReadFromJsonAsync<ProblemDetailsLike>(cancellationToken: ct);
            if (!string.IsNullOrWhiteSpace(pd?.Detail)) return pd!.Detail;
            if (!string.IsNullOrWhiteSpace(pd?.Title)) return pd!.Title;
        }
        catch
        {
            // ignore parse issues
        }

        var text = await res.Content.ReadAsStringAsync(ct);
        return string.IsNullOrWhiteSpace(text) ? $"Erro HTTP {(int)res.StatusCode}" : text;
    }

    private sealed record ProblemDetailsLike(string? Title, string? Detail);
}

