using AutoMapper;
using Domain.Models;
using Microsoft.Extensions.Configuration;
using Shared.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.MappingProfiles
{
    // used in "Core/Services/MappingProfiles/ProductProfile.cs"
    public class PictureUrlResolver(IConfiguration configuration) : IValueResolver<Product, ProductResultDto, string> // <source, desctination, type>
    {
    // if you can't access "IConfiguration" hover over it and install the package
        public string Resolve(Product source, ProductResultDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.PictureUrl)) return string.Empty;
            return $"{configuration["BaseUrl"]}/{source.PictureUrl}"; // "https://localhost:7152/{source.PictureUrl}"
        }
    }
}
