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
    public class StockTransactionMap : Profile
    {
        
       public StockTransactionMap() { 
        
        CreateMap<StockTransaction,StockTransactionResponse>().ForMember(dest => dest.ProductName,
                         opt => opt.MapFrom(src => src.Product.Name)).ForMember(dest => dest.WarehouseName,
                         opt => opt.MapFrom(src => src.Warehouse.Name)).ForMember(dest => dest.Location,
                         opt => opt.MapFrom(src => src.Warehouse.Location));

            CreateMap<StockTransaction, StockTransactionRequest>().ReverseMap();
        }

    }
}
