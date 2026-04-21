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
    public class StockTransactionRepositories(ERBDbContext context) : IStockTransactionRepositories
    {
        public async Task AddAsync(StockTransaction stock)
        {
           await context.StockTransactions.AddAsync(stock);
        }

        public async Task<IEnumerable<StockTransaction>> GetAllAsync()
        {
            return await context.StockTransactions.Include(s=>s.Product).Include(s=>s.Warehouse).ToListAsync();
        }
    }
}
