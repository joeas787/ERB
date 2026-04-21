using ERP.Domain.Entities;
using ERP.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTO
{
    public class StockTransactionResponse
    {

        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }

        public int Quantity { get; set; }
        public string Location { get; set; }
        public TransactionType Type { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string ReferenceNumber { get; set; }

    }
}
