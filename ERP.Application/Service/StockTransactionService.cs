using AutoMapper;
using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using ERP.Domain.Enum;
using ERP.Infrastructure.Abstract;
using ERP.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Service
{
    public class StockTransactionService(IStockTransactionRepositories repositories,ERBDbContext _context,IInventoryRepository inventoryRepository ,IMapper mapper) : IStockTransactionService
    {
        public async Task<int> AddTransactionAsync(StockTransactionRequest stock)
        {
            var inventory = await _context.Inventories
                .FirstOrDefaultAsync(i => i.ProductId == stock.ProductId && i.WarehouseId == stock.WarehouseId);

            if (inventory == null)
            {
                inventory = new Inventory
                {
                    ProductId = stock.ProductId,
                    WarehouseId = stock.WarehouseId,
                    Quantity = 0
                };
                await inventoryRepository.AddAsync(inventory);
            }

            if ((stock.Type == TransactionType.Out)
                && inventory.Quantity < stock.Quantity)
            {
                throw new Exception("Not enough stock in inventory");
            }

            if (stock.Type == TransactionType.In)
                inventory.Quantity += stock.Quantity;
            else if (stock.Type == TransactionType.Out)
                inventory.Quantity -= stock.Quantity;
            else if (stock.Type == TransactionType.Adjustment)
                inventory.Quantity = stock.Quantity;  

            var st= mapper.Map<StockTransaction>(stock);
            await repositories.AddAsync(st);

          return  await _context.SaveChangesAsync();
        }


        public async Task<IEnumerable<StockTransactionResponse>> GetAllAsync()
        {
            var stocks = await repositories.GetAllAsync();
            return  mapper.Map<IEnumerable<StockTransactionResponse>>(stocks);
        }
    }
}
