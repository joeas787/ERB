using ERP.Application.DTO;
using ERP.Application.Service;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;

namespace ERB.API.Controllers
{
    public class AuthController(IAuthService authService) :APIController
    {
        [HttpPost("Register")]
        public async Task<ActionResult<UserDto>> Register(Register register)
        {
            var result = await authService.RegisterAsync(register);
            return Ok(result);



        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(Login request)
        {
            var result = await authService.LoginAsync(request);
            return Ok(result);



        }
    }
}
