using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class WarehouseController(IWarehouseService service) : APIController
    {
        [HttpGet] 
        public async Task<IActionResult> GetAll()
        {

            var war = await service.GetAllAsync();
            return Ok(war);




        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {



            var war = await service.GetByIdAsync(id);
            if (war == null)
                return NotFound();
            return Ok(war);


        }
        [HttpPost]
        public async Task<IActionResult> Create(WarehouseDto warehouse)
        {




            var add = await service.AddAsync(warehouse);
            return Ok(add);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, WarehouseDto warehouse)
        {



            
            var update = await service.UpdateAsync(id,warehouse);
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



    }
}
