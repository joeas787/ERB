using AutoMapper;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Mapping
{
    public class ProductMap : Profile
    {

        public ProductMap() {

            CreateMap<Product, ProductResponse>()
               .ForMember(dest => dest.CategoryName,
                          opt => opt.MapFrom(src => src.Category.Name)).ForMember(dest => dest.TypeName,
                          opt => opt.MapFrom(src => src.Type.Name))
                          .ForMember(e => e.PictureUrl, o => o.MapFrom<ProductPictureUrl>());
            CreateMap<Product, ProductRequest>().ReverseMap();
           


        }
    }
    internal class ProductPictureUrl(IConfiguration configuration)
    : IValueResolver<Product, ProductResponse, string?>
    {
        public string? Resolve(Product source, ProductResponse destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrWhiteSpace(source.PictureUrl))
                return null;
            return $"{configuration["BaseUrl"]}{source.PictureUrl}";
        }
    }
}
