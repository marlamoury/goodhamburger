using GoodHamburger.Domain.Discounts;
using GoodHamburger.Domain.Menu;
using Xunit;

namespace GoodHamburger.Tests;

public sealed class DiscountPolicyTests
{
    [Fact]
    public void Sandwich_Side_Drink_Gets_20_Percent()
    {
        var items = new[]
        {
            MenuCatalog.GetByCode("X_BURGER"),
            MenuCatalog.GetByCode("FRIES"),
            MenuCatalog.GetByCode("SODA"),
        };

        var discount = DiscountEngine.Calculate(items, DiscountPolicy.DefaultRules);

        Assert.Equal(0.20m, discount.Percentage);
        Assert.Equal(1.90m, discount.Amount); // (5.00 + 2.00 + 2.50) * 20% = 1.90
    }

    [Fact]
    public void Sandwich_Drink_Gets_15_Percent()
    {
        var items = new[]
        {
            MenuCatalog.GetByCode("X_EGG"),
            MenuCatalog.GetByCode("SODA"),
        };

        var discount = DiscountEngine.Calculate(items, DiscountPolicy.DefaultRules);

        Assert.Equal(0.15m, discount.Percentage);
        Assert.Equal(1.05m, discount.Amount); // (4.50 + 2.50) * 15% = 1.05
    }

    [Fact]
    public void Sandwich_Side_Gets_10_Percent()
    {
        var items = new[]
        {
            MenuCatalog.GetByCode("X_BACON"),
            MenuCatalog.GetByCode("FRIES"),
        };

        var discount = DiscountEngine.Calculate(items, DiscountPolicy.DefaultRules);

        Assert.Equal(0.10m, discount.Percentage);
        Assert.Equal(0.90m, discount.Amount); // (7.00 + 2.00) * 10% = 0.90
    }

    [Fact]
    public void Only_Sandwich_Gets_No_Discount()
    {
        var items = new[]
        {
            MenuCatalog.GetByCode("X_BURGER"),
        };

        var discount = DiscountEngine.Calculate(items, DiscountPolicy.DefaultRules);

        Assert.Equal(0m, discount.Percentage);
        Assert.Equal(0m, discount.Amount);
    }
}

