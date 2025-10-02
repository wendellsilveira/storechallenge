using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StoreChallenge.Domain.Interfaces;
using StoreChallenge.Infrastructure.Context;
using StoreChallenge.Infrastructure.Repositories;

namespace StoreChallenge.Configuration.AppDependencies
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection serviceCollection, IConfiguration configuration)
        {
            var sqlServerConnection = configuration.GetConnectionString("DefaultConnection");

            serviceCollection.AddDbContext<AppDbContext>(options =>
                options.UseSqlServer(sqlServerConnection));

            serviceCollection.AddScoped<IUnitOfWork, UnitOfWork>();
            serviceCollection.AddScoped<ICustomerRepository, CustomerRepository>();
            serviceCollection.AddScoped<IProductRepository, ProductRepository>();
            serviceCollection.AddScoped<IOrderRepository, OrderRepository>();
            serviceCollection.AddScoped<IOrderItemRepository, OrderItemRepository>();

            //Configuração para uso do MediatR
            var handlers = AppDomain.CurrentDomain.Load("StoreChallenge.Application");
            serviceCollection.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(handlers));

            return serviceCollection;
        }
    }
}