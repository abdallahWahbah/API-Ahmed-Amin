using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Persistance.Data
{
    public class StoreDbContext : DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
     
        public StoreDbContext(DbContextOptions<StoreDbContext> options) : base(options)
        { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // to apply confurations for entities ("Infrastructure > Persistance > Data > Configurations > ...")
            // get all configurations for this "StoreDbContext" from anywhere in this project "Persistance"

            //modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly()); // get all configurations from the current project folders
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AssemblyReference).Assembly); // the same as above

            // ApplyConfigurationsFromAssembly: searches in a certain project for all classes implementing "IEntityTypeConfiguration" to get configurations for entities

            base.OnModelCreating(modelBuilder);
        }

        // Allow DI for StoreDbContext in program.cs
        // seeding data in program.cs in "seeding data" region 

        // we store migrations in "infrastructure > persistance > Data > Migrations"
        // so when "add-migration" >>> choose "Infrasctructure/Persistance" project and write
        // add-migration "initialCreate" -OutputDir Data/Migrations
    }
}
