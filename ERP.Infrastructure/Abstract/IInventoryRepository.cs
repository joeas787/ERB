using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Abstract
{
    public interface IInventoryRepository 
    {
        Task<IEnumerable<Inventory>> GetAllAsync();
        Task<Inventory> GetByIdAsync(int id);
        Task<int> AddAsync(Inventory inventory);
        Task<int> UpdateAsync(int id,Inventory inventory);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<Inventory>> GetByProductIdAsync(int productId);
        Task<IEnumerable<Inventory>> GetByWarehouseIdAsync(int warehouseId);

    }
}
