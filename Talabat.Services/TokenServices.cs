    using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Talabat.core.Entities.Identity;
using Talabat.core.Services;

namespace Talabat.Services
{
    public class TokenServices : ITokenServices
    {
        public TokenServices(IConfiguration configuration) 
        {
            _configuration = configuration;
        }

        public IConfiguration _configuration { get; }

        public async Task<string> CreateTokenAsync(AppUser User, UserManager<AppUser> userManager)
        {
            //payload
            //1-private Claims [User -Defined]
            var AuthClaims = new List<Claim>()
            {
                new Claim(ClaimTypes.Email,User.Email),
                new Claim(ClaimTypes.GivenName , User.DisplayName)
            };
            var UserRoles = await userManager.GetRolesAsync(User);
            foreach (var Role in UserRoles)
            {
                AuthClaims.Add(new Claim(ClaimTypes.Role, Role));
            }
            var AuthKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:Key"]));
            var Token = new JwtSecurityToken(

                issuer: _configuration["JWT:ValidIssuer"],
                audience: _configuration["JWT:ValidAudience"],
                expires: DateTime.Now.AddDays(double.Parse(_configuration["JWT:DurationInDays"])),
                claims: AuthClaims,
                signingCredentials: new SigningCredentials(AuthKey, SecurityAlgorithms.HmacSha256Signature)
                );
            return new JwtSecurityTokenHandler().WriteToken(Token);
            
        }
    }
}
