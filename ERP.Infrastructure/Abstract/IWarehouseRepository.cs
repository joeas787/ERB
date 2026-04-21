using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Abstract
{
    public interface IWarehouseRepository
    {
        Task<IEnumerable<Warehouse>> GetAllAsync();
        Task<Warehouse> GetByIdAsync(int id);
        Task<int> AddAsync(Warehouse warehouse);
        Task<int> UpdateAsync(int id,Warehouse warehouse);
        Task<bool> DeleteAsync(int id);

    }
}
