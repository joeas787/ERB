using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Abstract
{
    public interface ICategoriesRepositories
    {
        Task<IEnumerable<Category>> GetAllAsync();
        Task<int> AddAsync(Category category);

        Task<int> UpdateAsync(int id,Category category);
        Task<bool> DeleteAsync(int id);
        Task<Category> GetById(int id);


    }
}
