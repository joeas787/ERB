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
    public class InventoryRepository(ERBDbContext _context) : IInventoryRepository
    {
        public async Task<int> AddAsync(Inventory inventory)
        {
            await _context.Inventories.AddAsync(inventory);
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var inv = await _context.Inventories.FirstOrDefaultAsync(x => x.Id == id);
            if (inv == null)
                return false;
            _context.Inventories.Remove(inv);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<Inventory>> GetAllAsync()
        {
            return await _context.Inventories.Include(p => p.Warehouse).Include(p => p.Product).ToListAsync();
        }

        public async Task<Inventory> GetByIdAsync(int id)
        {
            return await _context.Inventories.FindAsync(id);
        }

        public async Task<IEnumerable<Inventory>> GetByProductIdAsync(int productId)
        {
          return await _context.Inventories.Include(i => i.Warehouse).Include(i => i.Product).Where(i => i.ProductId == productId).ToListAsync();
        }

        public async Task<IEnumerable<Inventory>> GetByWarehouseIdAsync(int warehouseId)
        {
           return await _context.Inventories.Include(i => i.Product).Include(p=>p.Warehouse).Where(i => i.WarehouseId == warehouseId).ToListAsync();
        }

        public async Task<int> UpdateAsync(int id,Inventory inventory)
        {
            var inv = await _context.Inventories.FirstOrDefaultAsync(x => x.Id == id);
            if (inv == null)
                return 0;

            inv.WarehouseId= inventory.WarehouseId;
            inv.ProductId= inventory.ProductId;
            inv.Quantity= inventory.Quantity;
            return await _context.SaveChangesAsync();
        }
    }
}
