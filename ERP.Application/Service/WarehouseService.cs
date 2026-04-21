using AutoMapper;
using Azure.Core;
using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using ERP.Infrastructure.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Service
{
    public class WarehouseService(IWarehouseRepository _repository, IMapper mapper) : IWarehouseService
    {
        public async Task<int> AddAsync(WarehouseDto warehouse)
        {
            var war = mapper.Map<Warehouse>(warehouse);
            return await _repository.AddAsync(war);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<WarehouseDto>> GetAllAsync()
        {
            var war = await _repository.GetAllAsync();
            return  mapper.Map<IEnumerable<WarehouseDto>>(war);
        }

        public async Task<WarehouseDto> GetByIdAsync(int id)
        {
            var war = await _repository.GetByIdAsync(id);
            return  mapper.Map<WarehouseDto>(war);
        }

        public async Task<int> UpdateAsync(int id,WarehouseDto warehouse)
        {
            var war = mapper.Map<Warehouse>(warehouse);
            return await _repository.UpdateAsync(id,war);
        }
    }
}
