using Domain.Contracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Persistance.Data;
using Persistance.Repositories;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Persistance
{
    public static class InfrastructureServicesRegisteration
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration config)
        {
            // Allow DI for StoreDbContext
            services.AddDbContext<StoreDbContext>(options =>
            {
                //options.UseSqlServer(builder.Configuration["ConnectionStrings: DefaultString"]);
                options.UseSqlServer(config.GetConnectionString("DefaultString")); // the same
            });

            // Allow DI for DbInitializer
            services.AddScoped<IDbInitializer, DbInitializer>();

            // Allow DI for UnitOfWork
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Allow DI for Redis
            services.AddSingleton<IConnectionMultiplexer>((serviceProdicer) =>
            {
                return ConnectionMultiplexer.Connect(config.GetConnectionString("Redis")!);
            });

            // Allow DI for IBasketRepository
            services.AddScoped<IBasketRepository, BasketRepository>();

            // Allow DI for ICacheRepository
            services.AddScoped<ICacheRepository, CacheRepository>();
            return services;
        }
    }
}
