using ERP.Application.DTO;
using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Abstract
{
    public interface IInventoryService
    {
        Task<IEnumerable<InventoryResponse>> GetAllAsync();
        Task<InventoryResponse> GetByIdAsync(int id);
        Task<int> AddAsync(InventoryRequest inventory);
        Task<int> UpdateAsync(int id, InventoryRequest inventory);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<InventoryResponse>> GetByProductIdAsync(int productId);
        Task<IEnumerable<InventoryResponse>> GetByWarehouseIdAsync(int warehouseId);

    }
}
