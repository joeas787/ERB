using ERP.Domain.Entities;
using ERP.Infrastructure.Abstract;
using ERP.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Repository
{
    public class CategoriesRepositories(ERBDbContext context) : ICategoriesRepositories
    {

        public async Task<int> AddAsync(Category category)
        {
            await context.Categories.AddAsync(category);
            return await context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var cat = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (cat == null)
                return false;
            context.Categories.Remove(cat);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            var cat = await context.Categories.ToListAsync();
            return cat;
        }

        public async Task<Category> GetById(int id)
        {
            var cat = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            return cat;

        }

        public async Task<int> UpdateAsync(int id,Category category)
        {
            var cat = await context.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (cat == null)
                return 0;
            cat.Name = category.Name;
            return await context.SaveChangesAsync();
        }
    }
}
