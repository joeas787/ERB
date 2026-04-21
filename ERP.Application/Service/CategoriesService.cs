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
    public class CategoriesService(ICategoriesRepositories repositories,IMapper mapper) : ICategoriesService
    {
        public async Task<int> AddAsync(CategoryDTO request)
        {
            var cat = mapper.Map<Category>(request);
            return await repositories.AddAsync(cat);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await repositories.DeleteAsync(id);

        }

        public async Task<IEnumerable<CategoryDTO>> GetAllAsync()
        {
            var cat = await repositories.GetAllAsync();
            return mapper.Map<IEnumerable<CategoryDTO>>(cat);
        }

        public async Task<CategoryDTO> GetByIdAsync(int id)
        {
            var cat= repositories.GetById(id);
            return mapper.Map<CategoryDTO>(cat);
        }

        public async Task<int> UpdateAsync(int id,CategoryDTO categories)
        {
            var cat =mapper.Map<Category>(categories);

            return await repositories.UpdateAsync(id,cat);
        }
    }
}
