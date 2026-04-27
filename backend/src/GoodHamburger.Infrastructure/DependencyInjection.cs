using GoodHamburger.Application.Abstractions;
using GoodHamburger.Infrastructure.Persistence;
using GoodHamburger.Infrastructure.Persistence.Ef;
using GoodHamburger.Infrastructure.Persistence.Ef.Repositories;
using GoodHamburger.Infrastructure.Time;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
// using Microsoft.Extensions.Hosting;

namespace GoodHamburger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddGoodHamburger(this IServiceCollection services, string? sqlServerConnectionString = null)
    {
        services.AddSingleton<IClock, SystemClock>();

        if (!string.IsNullOrWhiteSpace(sqlServerConnectionString))
        {
            services.AddDbContext<GoodHamburgerDbContext>(opt => opt.UseSqlServer(sqlServerConnectionString));
            services.AddScoped<IOrderRepository, EfOrderRepository>();
            services.AddScoped<IMenuRepository, EfMenuRepository>();
            services.AddScoped<IDiscountRuleRepository, EfDiscountRuleRepository>();
        }
        else
        {
            services.AddSingleton<IOrderRepository, InMemoryOrderRepository>();
            services.AddSingleton<IMenuRepository, InMemoryMenuRepository>();
            services.AddSingleton<IDiscountRuleRepository, InMemoryDiscountRuleRepository>();
        }

        return services;
    }
}

