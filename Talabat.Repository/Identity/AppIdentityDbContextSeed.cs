using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Identity;

namespace Talabat.Repository.Identity
{
    public static class AppIdentityDbContextSeed
    {
        public static async Task SeedUserAsync(UserManager<AppUser> userManager)
        {
            if (!userManager.Users.Any())
                { 
                var User = new AppUser()
                {
                    DisplayName = "Mohamed Saleh",
                    Email = "www.mosaleh@gmail.com",
                    UserName = "mosaleh",
                    PhoneNumber = "01123878584"
                };
                await userManager.CreateAsync(User, "Pa$$w0rd");
            }
        }
    }
}
