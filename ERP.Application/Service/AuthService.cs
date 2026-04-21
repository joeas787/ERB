using ERP.Application.DTO;
using ERP.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Application.Service
{
    public class AuthService(UserManager<AppUser> _userManager,IConfiguration configuration) : IAuthService
    {
        public async Task<UserDto> LoginAsync(Login loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.Email);
            if (user == null)
                throw new Exception("Invalid email or password");
            var result = await _userManager.CheckPasswordAsync(user, loginRequest.Password);
            if (!result)
                throw new Exception("Invalid email or password");
            var token = await GetToken(user);

            return new UserDto(user.Email, user.DisplayName, token);
        }

        public async Task<UserDto> RegisterAsync(Register registerRequest)
        {
            var user = new AppUser
            {
                Email = registerRequest.Email,
                DisplayName = registerRequest.DisplayName,
                UserName = registerRequest.UserName,
                PhoneNumber = registerRequest.PhoneNumber



            };

            var result = await _userManager.CreateAsync(user, registerRequest.Password);

            var token = await GetToken(user);
            return new UserDto(user.Email, user.DisplayName, token);
        }
        //
        public async Task<string> GetToken(AppUser user)
        {




            List<Claim> claims = [
              new (JwtRegisteredClaimNames.Name,user.DisplayName),
                 new (JwtRegisteredClaimNames.Email,user.Email)


              ];
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));
            var KKey = "MyApiProjectMyApiProjectMyApiProject";
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(KKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var token = new JwtSecurityToken(claims: claims,
                issuer: configuration["JWTOptions:Issuer"],
                audience: configuration["JWTOptions:Audience"],
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds);
            return new JwtSecurityTokenHandler().WriteToken(token);

        }
    }
}
