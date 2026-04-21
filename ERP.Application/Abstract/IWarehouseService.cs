using ERP.Application.DTO;
using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Abstract
{
    public interface IWarehouseService
    {
        Task<IEnumerable<WarehouseDto>> GetAllAsync();
        Task<WarehouseDto> GetByIdAsync(int id);
        Task<int> AddAsync(WarehouseDto warehouse);
        Task<int> UpdateAsync(int id,WarehouseDto warehouse);
        Task<bool> DeleteAsync(int id);

    }
}
