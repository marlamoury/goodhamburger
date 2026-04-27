using GoodHamburger.Application.Orders.Commands;
using GoodHamburger.Application.Orders.Queries;
using GoodHamburger.Application.Orders;
using GoodHamburger.Application.Menu.Commands;
using GoodHamburger.Application.Menu.Queries;
using GoodHamburger.Application.Discounts.Commands;
using GoodHamburger.Application.Discounts.Queries;
using Microsoft.Extensions.DependencyInjection;

namespace GoodHamburger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddGoodHamburgerApplication(this IServiceCollection services)
    {
        services.AddScoped<OrderPricingService>();

        services.AddScoped<ListMenuHandler>();
        services.AddScoped<UpsertMenuItemHandler>();
        services.AddScoped<RemoveMenuItemHandler>();

        services.AddScoped<ListDiscountRulesHandler>();
        services.AddScoped<UpsertDiscountRuleHandler>();
        services.AddScoped<RemoveDiscountRuleHandler>();

        services.AddScoped<ListOrdersHandler>();
        services.AddScoped<GetOrderByIdHandler>();
        services.AddScoped<CreateOrderHandler>();
        services.AddScoped<UpdateOrderHandler>();
        services.AddScoped<RemoveOrderHandler>();
        return services;
    }
}

