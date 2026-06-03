using Shared;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Abstractions
{
    public interface IProductService // used in "Core/services/ProductService.cs"
    {
        // get all products
        //Task<IEnumerable<ProductResultDto>> GetAllProductsAsync(int? brandId, int? typeId, string? sort, int pageIndex = 1, int pageSize = 5);
        Task<PaginationResponse<ProductResultDto>> GetAllProductsAsync(ProductSpecificationsParameters specParams);

        // get product by id
        Task<ProductResultDto?> GetProductByIdAsync(int id); // nullable

        // get all brands
        Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync();

        // get all types
        Task<IEnumerable<TypeResultDto>> GetAllTypesAsync();
    }
}
