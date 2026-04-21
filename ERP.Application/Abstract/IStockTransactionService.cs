using ERP.Application.DTO;
using ERP.Domain.Entities;
using ERP.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Abstract
{
    public interface IStockTransactionService
    {

        public Task<IEnumerable<StockTransactionResponse>> GetAllAsync();
        public Task<int> AddTransactionAsync(StockTransactionRequest stock);


    }
}
