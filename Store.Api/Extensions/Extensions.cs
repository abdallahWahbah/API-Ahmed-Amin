using Domain.Contracts;
using Microsoft.AspNetCore.Mvc;
using Persistance;
using Services;
using Shared.ErrorModels;
using Store.Api.Middlewares;

namespace Store.Api.Extensions
{
    public static class Extensions // the main purpose: adding configuration for all services
    {
        public static IServiceCollection RegisterAllServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddBuiltInServices();
            services.AddSwaggerServices();

            // Allow DI for StoreDbContext, DbInitializer, UnitOfWork
            services.AddInfrastructureServices(configuration);

            // Allow DI for ServiceManager, AutoMapper
            services.AddApplicationServices();

            services.ConfigureServices();
            return services;
        }
        private static IServiceCollection AddBuiltInServices(this IServiceCollection services)
        {
            services.AddControllers();

            return services;
        }
        private static IServiceCollection AddSwaggerServices(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            return services;
        }
        private static IServiceCollection ConfigureServices(this IServiceCollection services)
        {
            // shaping validation errors (data annotation)
            services.Configure<ApiBehaviorOptions>(config =>
            {
                config.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(m => m.Value.Errors.Any())
                                 .Select(m => new ValidationError()
                                 {
                                     Field = m.Key,
                                     Errors = m.Value.Errors.Select(errors => errors.ErrorMessage)
                                 });
                    var response = new ValidationErrorResponse()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(response);
                };
            });

            return services;
        }

        public static async Task<WebApplication> ConfigureMiddlewares(this WebApplication app)
        {
            await app.InitializeDatabaseAsync();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseGlobalErrorHandling();

            app.UseStaticFiles();
            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.MapControllers();

            return app;
        }

        private static async Task<WebApplication> InitializeDatabaseAsync(this WebApplication app)
        {
            // -------------------- seeding data -------------------- 
            // so that when going on production, no need to update-database manually
            #region seeding data from "infrastructure/persistence/DbInitializer"
            using var scope = app.Services.CreateScope();
            var dbInitializer = scope.ServiceProvider.GetRequiredService<IDbInitializer>(); // ask CLR for instance from DbInitializer
            await dbInitializer.InitializeAsync();
            #endregion

            return app;
        }
        private static WebApplication UseGlobalErrorHandling (this WebApplication app)
        {
            app.UseMiddleware<GlobalErrorHandlingMiddleware>(); // custom middleware

            return app;
        }

    }
}
