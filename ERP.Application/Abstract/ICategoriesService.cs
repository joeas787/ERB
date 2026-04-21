using ERP.Application.DTO;
using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Abstract
{
    public interface ICategoriesService
    {
        Task<IEnumerable<CategoryDTO>> GetAllAsync();
        Task<int> AddAsync(CategoryDTO request);
        Task<int> UpdateAsync(int id,CategoryDTO request);

        Task<bool> DeleteAsync(int id);
        Task<CategoryDTO> GetByIdAsync(int id);
    }
}
