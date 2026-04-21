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
    public class WarehouseMap : Profile
    {

        public WarehouseMap() { 
        CreateMap<Warehouse,WarehouseDto>().ReverseMap();
        
        }
    }
}
