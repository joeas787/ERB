using ERP.Application.Abstract;
using ERP.Application.DTO;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class StockTransactionController(IStockTransactionService service) : APIController
    {
        [HttpGet]
        public async Task<ActionResult<StockTransactionResponse>> GetAll()
        {

            var stocks=await service.GetAllAsync();

            return Ok(stocks);
        }

        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> Add(StockTransactionRequest stock)
        {


           var s= await service.AddTransactionAsync(stock);
            return Ok(s);




        }


    }
}
