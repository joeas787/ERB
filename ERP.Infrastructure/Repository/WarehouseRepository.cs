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
    public class WarehouseRepository(ERBDbContext _context) : IWarehouseRepository
    {
        public async Task<IEnumerable<Warehouse>> GetAllAsync() {return await _context.Warehouses.ToListAsync(); }
        public async Task<Warehouse> GetByIdAsync(int id) => await _context.Warehouses.FindAsync(id);
        public async Task<int> AddAsync(Warehouse warehouse)
        {
            await _context.Warehouses.AddAsync(warehouse);
          return  await _context.SaveChangesAsync();
        }
        public async Task<int> UpdateAsync(int id,Warehouse warehouse)
        {
            var war = await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (war == null)
                return 0;
           
            war.Name = warehouse.Name;
            war.Location = warehouse.Location;
            return await _context.SaveChangesAsync();
        }
        public async Task<bool> DeleteAsync(int id)
        {
            var war=await _context.Warehouses.FirstOrDefaultAsync(x => x.Id == id);
            if (war == null)
                return false;
            _context.Warehouses.Remove(war);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
