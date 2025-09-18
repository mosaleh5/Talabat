using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Talabat.core.Entities.Identity;
namespace Talabat.Extensions
{
    public static class UserManagerExtension
    {
        public static async Task<AppUser?> FindUserWithAddressAsync(this UserManager<AppUser> userManger , ClaimsPrincipal User)
        {
             var email = User.FindFirstValue(ClaimTypes.Email);
             var user =await  userManger.Users.Include(U => U.Address).FirstOrDefaultAsync(U => U.Email == email);

            return user;   
        }
    }
}
