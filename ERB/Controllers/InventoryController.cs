using ERP.Application.Abstract;
using ERP.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class InventoryController(IInventoryService service) : APIController
    {

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {

            var inv  = await service.GetAllAsync();
            return Ok(inv);




        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {



            var inv = await service.GetByIdAsync(id);
            if (inv == null)
                return NotFound();
            return Ok(inv);


        }
        [HttpPost]
        public async Task<IActionResult> Create(InventoryRequest inventory)
        {




            var add = await service.AddAsync(inventory);
            return Ok(add);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, InventoryRequest inventory)
        {




            var update = await service.UpdateAsync(id, inventory);
            if (update == 0)
                return NotFound();
            return Ok(update);




        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {

            var delete = await service.DeleteAsync(id);
            if (delete == false)
                return NotFound();
            return Ok(delete);


        }
        [HttpGet("byProduct/{productId}")]
        public async Task<IActionResult> GetByProduct(int productId)
        {


            var product = await service.GetByProductIdAsync(productId);
            return Ok(product);



        }
        [HttpGet("byWarehouse/{warehouseId}")]
        public async Task<IActionResult> GetByWarehouse(int warehouseId)
        {
            var warhouse = await service.GetByWarehouseIdAsync(warehouseId);

            return Ok(warhouse);



        }

    }
}
