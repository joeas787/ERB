using ERP.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Domain.Entities
{
    public class StockTransaction : BaseEntity
    {
        public int ProductId { get; set; }
        public Product Product { get; set; }

        public int WarehouseId { get; set; }
        public Warehouse Warehouse { get; set; }

        public int Quantity { get; set; }

        public TransactionType Type { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public string ReferenceNumber { get; set; }





    }
}
