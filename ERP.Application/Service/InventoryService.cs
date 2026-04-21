using AutoMapper;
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
    public class InventoryService(IInventoryRepository _repository,IMapper mapper) : IInventoryService
    {
        public async Task<int> AddAsync(InventoryRequest inventory)
        {
            var inv = mapper.Map<Inventory>(inventory);
            return await _repository.AddAsync(inv);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<InventoryResponse>> GetAllAsync()
        {
            var inv = await _repository.GetAllAsync();
            return mapper.Map<IEnumerable<InventoryResponse>>(inv);
        }

        public async Task<InventoryResponse> GetByIdAsync(int id)
        {
            var inv = await _repository.GetByIdAsync(id);
            return mapper.Map<InventoryResponse>(inv);
        }

        public async Task<IEnumerable<InventoryResponse>> GetByProductIdAsync(int productId)
        {
           var products= await _repository.GetByProductIdAsync(productId);
            return mapper.Map<IEnumerable<InventoryResponse>>(products);
        }

        public async Task<IEnumerable<InventoryResponse>> GetByWarehouseIdAsync(int warehouseId)
        {
            var Warehouse = await _repository.GetByWarehouseIdAsync(warehouseId);
            return mapper.Map<IEnumerable<InventoryResponse>>(Warehouse);

        }

        public async Task<int> UpdateAsync(int id, InventoryRequest inventory)
        {
            var inv = mapper.Map<Inventory>(inventory);

            return await _repository.UpdateAsync(id, inv);
        }
    }
}
