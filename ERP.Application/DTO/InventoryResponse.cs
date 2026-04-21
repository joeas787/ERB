using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTO
{
    public class InventoryResponse
    {
        public int Quantity { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; }

        public int WarehouseId { get; set; }

        public string WarehouseName { get; set; }

    }
}
