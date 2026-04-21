using ERP.Application.DTO;
using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Abstract
{
    public interface IProductService
    {
        Task<IEnumerable<ProductResponse>> GetAllAsync();
        Task<ProductResponse> GetByIdAsync(int id);
        Task<int> AddAsync(ProductRequest product);
        Task<int> UpdateAsync(int id,ProductRequest product);
        Task<bool> DeleteAsync(int id);
        Task<IEnumerable<ProductResponse>> GetByCategoryIdAsync(int categoryId);

        Task<IEnumerable<ProductResponse>> GetByBrandIdAsync(int TypeId);


    }
}
