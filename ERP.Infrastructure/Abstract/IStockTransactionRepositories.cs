using ERP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure.Abstract
{
    public interface IStockTransactionRepositories
    {

        public Task<IEnumerable<StockTransaction>> GetAllAsync();
        public Task AddAsync(StockTransaction stock);



    }
}
