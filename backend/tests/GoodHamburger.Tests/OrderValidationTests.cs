using GoodHamburger.Domain.Common;
using GoodHamburger.Domain.Menu;
using GoodHamburger.Domain.Orders;
using Xunit;

namespace GoodHamburger.Tests;

public sealed class OrderValidationTests
{
    [Fact]
    public void Requires_Exactly_One_Sandwich()
    {
        var now = DateTimeOffset.UtcNow;

        var ex = Assert.Throws<DomainException>(() =>
            new Order(OrderId.New(), new[] { MenuCatalog.GetByCode("FRIES") }, now));

        Assert.Contains("exatamente 1 sanduíche", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Rejects_More_Than_One_Side()
    {
        var now = DateTimeOffset.UtcNow;

        var ex = Assert.Throws<DomainException>(() =>
            new Order(
                OrderId.New(),
                new[]
                {
                    MenuCatalog.GetByCode("X_BURGER"),
                    MenuCatalog.GetByCode("FRIES"),
                    MenuCatalog.GetByCode("FRIES"),
                },
                now));

        Assert.Contains("só é permitido 1 batata", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Rejects_More_Than_One_Drink()
    {
        var now = DateTimeOffset.UtcNow;

        var ex = Assert.Throws<DomainException>(() =>
            new Order(
                OrderId.New(),
                new[]
                {
                    MenuCatalog.GetByCode("X_BURGER"),
                    MenuCatalog.GetByCode("SODA"),
                    MenuCatalog.GetByCode("SODA"),
                },
                now));

        Assert.Contains("só é permitido 1 refrigerante", ex.Message, StringComparison.OrdinalIgnoreCase);
    }
}

