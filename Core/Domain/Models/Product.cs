using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Product : BaseEntity<int>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }

        // Navigation Properties
        // configuration for this entity "Product" are in folder >>>
        // Infrastructure > Persistence > Data > Configurations > ProductConfiguration.cs
        public int BrandId { get; set; } // FK
        public ProductBrand ProductBrand { get; set; }
        public int TypeId { get; set; } // FK
        public ProductType ProductType { get; set; }
    }
}
