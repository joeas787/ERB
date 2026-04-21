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
    public class ProductRepository(ERBDbContext _context) : IProductRepository
    {


        public async Task<IEnumerable<Product>> GetAllAsync()
        {
          return  await _context.Products.Include(p => p.Category).Include(p => p.Type).ToListAsync();
        }
        public async Task<Product> GetByIdAsync(int id)
        { 
            return await _context.Products.Include(p => p.Category).Include(p=>p.Type).FirstOrDefaultAsync(p => p.Id == id);
        }
        public async Task<int> AddAsync(Product product)
        {
           _context.Products.AddAsync(product);
           return  await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateAsync(int id,Product product)
        {
            var p = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null)
                return 0;
            p.Name = product.Name;
            p.Description = product.Description;
            p.Price = product.Price;
            p.CategoryId = product.CategoryId;
           
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {

            var p = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
            if (p == null)
                return false;
            _context.Products.Remove(p);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Product>> GetByCategoryIdAsync(int categoryId)
        {
            return await _context.Products
                .Where(p => p.CategoryId == categoryId)
                .Include(p => p.Category).Include(p => p.Type)
                .ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetByTypeIdAsync(int TypeId)
        {
            return await _context.Products
                 .Where(p => p.TypeId == TypeId)
                 .Include(p => p.Category).Include(p => p.Type)
                 .ToListAsync();
        }
    }
}
