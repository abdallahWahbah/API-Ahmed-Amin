using AutoMapper;
using Domain.Contracts;
using Domain.Exceptions;
using Domain.Models;
using Services.Abstractions;
using Services.Sprecifications;
using Shared;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    // used in "Core/Services/ServiceManager.cs"
    public class ProductService(IUnitOfWork unitOfWork, IMapper mapper) : IProductService // Primary Constructor (C# 12)
    {
        //private IUnitOfWork unitOfWork;
        //private IMapper mapper;
        //public ProductService(IUnitOfWork _unitOfWork, IMapper _mapper)
        //{
        //    unitOfWork = _unitOfWork;
        //    mapper = _mapper;
        //}

        //public async Task<IEnumerable<ProductResultDto>> GetAllProductsAsync(int? brandId, int? typeId, string? sort, int pageIndex = 1, int pageSize = 5)
        public async Task<PaginationResponse<ProductResultDto>> GetAllProductsAsync(ProductSpecificationsParameters specParams)
        {
            var spec = new ProductWithBrandsAndTypesSpecifications(specParams);

            var products = await unitOfWork.GetRepository<Product, int>().GetAllAsync(spec);

            var specCount = new ProductWithCountSpecifications(specParams);

            var count = await unitOfWork.GetRepository<Product, int>().CountAsync(specCount);

            var results = mapper.Map<IEnumerable<ProductResultDto>>(products);
            
            return new PaginationResponse<ProductResultDto>(specParams.PageIndex, specParams.PageSize, count, results);
        }
        public async Task<ProductResultDto?> GetProductByIdAsync(int id)
        {
            var spec = new ProductWithBrandsAndTypesSpecifications(id);

            var product = await unitOfWork.GetRepository<Product, int>().GetAsync(spec);
            if (product is null) throw new ProductNotFoundException(id);
            var result = mapper.Map<ProductResultDto>(product);
            return result;
        }
        public async Task<IEnumerable<BrandResultDto>> GetAllBrandsAsync()
        {
            var brands = await unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync();
            var results = mapper.Map<IEnumerable<BrandResultDto>>(brands);
            return results;
        }
        public async Task<IEnumerable<TypeResultDto>> GetAllTypesAsync()
        {
            var types = await unitOfWork.GetRepository<ProductType, int>().GetAllAsync();
            var results = mapper.Map<IEnumerable<TypeResultDto>>(types);
            return results;
        }

    }
}
