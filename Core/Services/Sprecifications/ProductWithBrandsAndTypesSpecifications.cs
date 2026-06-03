using Domain.Models;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Services.Sprecifications
{
    // used in "Core/Services/ProductService.cs"
    public class ProductWithBrandsAndTypesSpecifications : BaseSpecifications<Product, int>
    {
        // get one product
        public ProductWithBrandsAndTypesSpecifications(int id) : base(p => p.Id == id)
        {
            ApplyIncludes();
        }
        // get all products (null >> no criteria (no "Where"))
        //public ProductWithBrandsAndTypesSpecifications(int? brandId, int? typeId, string? sort, int pageIndex, int pageSize)
        public ProductWithBrandsAndTypesSpecifications(ProductSpecificationsParameters specParams)
            : base(p =>
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search.ToLower()))
                &&
                (!specParams.BrandId.HasValue || p.BrandId == specParams.BrandId) 
                && 
                (!specParams.TypeId.HasValue || p.TypeId == specParams.TypeId)
              ) 
        {
            ApplyIncludes();

            ApplySorting(specParams.Sort);

            ApplyPagination(specParams.PageIndex, specParams.PageSize);
        }


        private void ApplyIncludes()
        {
            AddIncludeExpression(p => p.ProductBrand);
            AddIncludeExpression(p => p.ProductType);
        }
        private void ApplySorting(string? sort)
        {
            if (!string.IsNullOrEmpty(sort))
            {
                switch (sort.ToLower())
                {
                    case "namedesc":
                        AddOrderByDescending(p => p.Name);
                        break;
                    case "priceasc":
                        AddOrderBy(p => p.Price);
                        break;
                    case "pricedesc":
                        AddOrderByDescending(p => p.Price);
                        break;
                    default:
                        AddOrderBy(p => p.Name);
                        break;
                }
            }
            else
            {
                AddOrderBy(p => p.Name);
            }
        }
    }
}
