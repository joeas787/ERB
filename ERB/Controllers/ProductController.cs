using ERP.Application.Abstract;
using ERP.Application.DTO;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class ProductController(IProductService service) : APIController
    {
        [HttpGet]
        public async Task<ActionResult<ProductResponse>> GetAll()
        {

            var products = await service.GetAllAsync();
            return Ok(products);



        }
        [HttpPost]
        public async Task<ActionResult<ProductRequest>> Add(ProductRequest productRequest)
        {

            var add = await service.AddAsync(productRequest);
            return Ok(add);





        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await service.GetByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductRequest product)
        {
           
           if(await service.UpdateAsync(id,product)>0)
            return Ok(product);
            return NotFound();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
          if(await service.DeleteAsync(id)== true)
            return Ok();
          return NotFound();
        }

        [HttpGet("byBrand/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var products = await service.GetByCategoryIdAsync(categoryId);
            return Ok(products);
        }

        [HttpGet("byType/{typeId}")]
        public async Task<IActionResult> GetByType(int typeId)
        {
            var products = await service.GetByBrandIdAsync(typeId);
            return Ok(products);
        }


    }
}
