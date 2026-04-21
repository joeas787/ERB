using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTO
{
    public class InventoryRequest
    {
        public int Quantity { get; set; }
        public int ProductId { get; set; }

        public int WarehouseId { get; set; }
    }
}
