using ERP.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Service
{
    public interface IAuthService
    {
        Task<UserDto> LoginAsync(Login loginRequest);
        Task<UserDto> RegisterAsync(Register registerRequest);
    }
}
