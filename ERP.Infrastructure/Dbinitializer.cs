using ERP.Domain.Entities;
using ERP.Infrastructure.Abstract;
using ERP.Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Infrastructure
{
    public class Dbinitializer(AuthDbContext authDbContext, RoleManager<IdentityRole> roleManager
    , UserManager<AppUser> userManager, ILogger<Dbinitializer> logger)
    : IDbinitializer
    {
        public async Task initializerAuthAsync()
        {

            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if (!userManager.Users.Any())
            {
                var superAdminUser = new AppUser
                {
                    DisplayName = "Super Admin",
                    Email = "SuperAdmin@gmail.com",
                    UserName = "SuperAdmin",
                    PhoneNumber = "0123465789"
                };

                var adminUser = new AppUser
                {
                    DisplayName = "Admin",
                    Email = "Admin@gmail.com",
                    UserName = "Admin",
                    PhoneNumber = "0123465789"

                };

                await userManager.CreateAsync(superAdminUser, "Passw0rd@123");
                await userManager.CreateAsync(adminUser, "Passw0rd@123");


                await userManager.AddToRoleAsync(superAdminUser, "SuperAdmin");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }
        }
    }
}
