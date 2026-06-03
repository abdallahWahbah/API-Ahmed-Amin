using AutoMapper;
using Domain.Models;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    public class ProductProfile : Profile
    {
        // used in "Core/Services/ProductService.cs"
        public ProductProfile()
        {
            CreateMap<Product, ProductResultDto>() // Map from "Product" to "ProductResultDto"
                .ForMember(dest => dest.BrandName, option => option.MapFrom(source => source.ProductBrand.Name))
                .ForMember(dest => dest.TypeName, option => option.MapFrom(source => source.ProductType.Name))
                //.ForMember(dest => dest.PictureUrl, option => option.MapFrom(source => $"https://localhost:7152/{source.PictureUrl}"));
                .ForMember(dest => dest.PictureUrl, option => option.MapFrom<PictureUrlResolver>());

            CreateMap<ProductBrand, BrandResultDto>();
            CreateMap<ProductType, TypeResultDto>();
        }
    }
}
