using Microsoft.Extensions.DependencyInjection;
using Services.Abstractions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public static class ApplicationServicesRegisteration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services)
        {
            // Allow DI for ServiceManager
            services.AddScoped<IServiceManager, ServiceManager>();

            // Allow DI for AutoMapper
            services.AddAutoMapper(typeof(ServicesReference).Assembly);

            return services;
        }
    }
}
