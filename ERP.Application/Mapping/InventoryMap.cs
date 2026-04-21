using AutoMapper;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Mapping
{
    public class InventoryMap : Profile
    {

       public InventoryMap()
        {
            CreateMap<Inventory, InventoryResponse>()
              .ForMember(dest => dest.ProductName,
                         opt => opt.MapFrom(src => src.Product.Name)).ForMember(dest => dest.WarehouseName,
                         opt => opt.MapFrom(src => src.Warehouse.Name));
            CreateMap<Inventory, InventoryRequest>().ReverseMap();



        }




    }
}
