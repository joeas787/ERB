using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class BrandController(ICategoriesService service) : APIController
    {
        [HttpGet]
        public async Task<ActionResult<CategoryDTO>> GetAll()
        {

            var cat = await service.GetAllAsync();
            return Ok(cat);



        }
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategorie(int id)
        {

            var cat = await service.GetByIdAsync(id);
            if (cat == null)
                return NotFound();
            return Ok(cat);



        }
        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> Add(CategoryDTO categoriesRequest)
        {

            var add = await service.AddAsync(categoriesRequest);
            return Ok(add);





        }
        [HttpPut]
        public async Task<ActionResult> Update(int id,CategoryDTO categories)
        {
           
            var update = await service.UpdateAsync(id,categories);
            if (update == 0)
                return NotFound();
            return Ok(update);





        }
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {

            var delete = await service.DeleteAsync(id);
            if (delete == false)
                return NotFound();
            return Ok(delete);





        }

    }
}
