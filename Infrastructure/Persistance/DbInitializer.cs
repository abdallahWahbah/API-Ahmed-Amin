using Domain.Contracts;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Persistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Persistance
{
    public class DbInitializer : IDbInitializer
    {
        private StoreDbContext context;

        public DbInitializer(StoreDbContext _context)
        {
            context = _context;
        }

        // we call this function in program.cs in "seeding data" region 
        public async Task InitializeAsync()
        {
            try
            {
                // create DB if not exists && apply any pending migrations
                if (context.Database.GetPendingMigrations().Any()) // returns true if there is "any" pending migration (not applied yet)
                {
                    await context.Database.MigrateAsync();
                }

                // ------------- seeding data from "Infrastructure/Persistance/Data/Seeding" ------------- 

                // seeding ProductTypes data
                if (!context.ProductTypes.Any())
                {
                    // read all data as string
                    var typesData = await File.ReadAllTextAsync("..\\Infrastructure\\Persistance\\Data\\Seeding\\types.json"); 
                    // to get the path of types >> right click on types.json, copy full path

                    // convert string to List<ProductType>
                    List<ProductType> types = JsonSerializer.Deserialize<List<ProductType>>(typesData);

                    // add List<ProductType> to DB
                    if (types is not null && types.Any())
                    {
                        await context.ProductTypes.AddRangeAsync(types);
                        await context.SaveChangesAsync();
                    }
                }

                // seeding ProductBrands data
                if (!context.ProductBrands.Any())
                {
                    var brandsData = await File.ReadAllTextAsync("..\\Infrastructure\\Persistance\\Data\\Seeding\\brands.json");
                    List<ProductBrand> brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                    if (brands is not null && brands.Any())
                    {
                        await context.ProductBrands.AddRangeAsync(brands);
                        await context.SaveChangesAsync();
                    }
                }

                // seeding Products data
                if (!context.Products.Any())
                {
                    var productsData = await File.ReadAllTextAsync("..\\Infrastructure\\Persistance\\Data\\Seeding\\products.json");
                    List<Product> products = JsonSerializer.Deserialize<List<Product>>(productsData);
                    if (products is not null && products.Any())
                    {
                        await context.Products.AddRangeAsync(products);
                        await context.SaveChangesAsync();
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
            }
        }
    }
}
