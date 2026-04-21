using ERP.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTO
{
    public class StockTransactionRequest
    {
        public int ProductId { get; set; }

        public int WarehouseId { get; set; }

        public int Quantity { get; set; }

        public TransactionType Type { get; set; }

        public string? ReferenceNumber { get; set; }


    }
}
