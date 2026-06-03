using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; }

        // Navigation Properties
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
