
using Domain.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Persistance;
using Persistance.Data;
using Services;
using Services.Abstractions;
using Shared.ErrorModels;
using Store.Api.Extensions;
using Store.Api.Middlewares;

namespace Store.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.RegisterAllServices(builder.Configuration);




            var app = builder.Build();






            await app.ConfigureMiddlewares();

            app.Run();
        }
    }
}
