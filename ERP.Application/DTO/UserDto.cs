using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.DTO
{
   public record class UserDto(string Email, string DisplayName, string Token);
   
}
