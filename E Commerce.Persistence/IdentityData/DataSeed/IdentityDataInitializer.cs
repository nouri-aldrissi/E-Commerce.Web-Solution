using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.IdentityModule;
using E_Commerce.Persistence.Data.DataSeed;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace E_Commerce.Persistence.IdentityData.DataSeed
{
    public class IdentityDataInitializer : IDataInitializer
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ILogger<IdentityDataInitializer> _logger;

        public IdentityDataInitializer(UserManager<ApplicationUser> userManager , RoleManager<IdentityRole> roleManager , ILogger<IdentityDataInitializer> logger ) 
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _logger = logger;
        }

      
        public async Task InitializeAsync()
        {
            try
            {
                if (!_roleManager.Roles.Any())
                {
                    await _roleManager.CreateAsync(new IdentityRole("Admin"));
                    await _roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                }
                if (!_userManager.Users.Any())
                {
                    var User01 = new ApplicationUser
                    { DisplayName = "Mohamed Tarek", Email = "Mohamed@gmai.com", UserName = "MohamedTarek", PhoneNumber = "0123456789" };

                    var User02 = new ApplicationUser
                    { DisplayName = "Salma Amr", Email = "Salma@gmai.com", UserName = "SalmaAmr", PhoneNumber = "0123456789" };

                    await _userManager.CreateAsync(User01, "P@ssw0rd");
                    await _userManager.CreateAsync(User02, "P@ssw0rd");

                    await _userManager.AddToRoleAsync(User01, "Admin");
                    await _userManager.AddToRoleAsync(User02, "SuperAdmin");
                }
              
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while seeding Identity Database : Message {ex}");
            }
        }
    }
}
