using Customer.Application.Abstractions.Cache;
using Customer.Application.Abstractions.Persistances.Customer;
using Customer.Application.Abstractions.Services.Order;
using Customer.Infrastructure.Cache;
using Customer.Infrastructure.Order;
using Customer.Infrastructure.Persistence;
using Customer.Infrastructure.Persistence.Customer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Customer.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        #region Services
        services.AddScoped<ICacheService, RedisCacheService>();
        services.AddScoped<IOrderService, OrderService>();
        #endregion

        #region Repository

        services.AddScoped<ICustomerRepository, CustomerRepository>();
        

        #endregion

        #region DbContext

           /* services.AddDbContext<AppDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("CustomerDbConnection")));
            */
        

        #endregion
        
        
        return services;
    }
}