using GoodHamburger.Application.Abstractions;
using GoodHamburger.Domain.Discounts;
using GoodHamburger.Domain.Orders;

namespace GoodHamburger.Application.Orders;

public sealed class OrderPricingService
{
    private readonly IDiscountRuleRepository _discounts;

    public OrderPricingService(IDiscountRuleRepository discounts) => _discounts = discounts;

    public async Task<(decimal subtotal, DiscountResult discount, decimal total)> PriceAsync(Order order, CancellationToken ct)
    {
        var rules = await _discounts.ListAsync(ct);
        var subtotal = order.Subtotal;
        var discount = DiscountEngine.Calculate(order.Items, rules);
        var total = subtotal - discount.Amount;
        return (subtotal, discount, total);
    }
}

