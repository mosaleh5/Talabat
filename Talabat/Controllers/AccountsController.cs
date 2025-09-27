using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.core.Entities.Identity;
using Talabat.core.Services;
using Talabat.DTOs;
using Talabat.Errors;
using Talabat.Extensions;

namespace Talabat.Controllers
{

    public class AccountsController : ApiBaseController
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly ITokenServices _tokenServices;
        private readonly IMapper _mapper;

        public AccountsController(UserManager<AppUser> userManger , SignInManager<AppUser> signInManager,ITokenServices tokenServices , IMapper mapper)
        {
            _userManager = userManger;
            _signInManager = signInManager;
            _tokenServices = tokenServices;
            _mapper = mapper;
        }

        //register
        [HttpPost("register")]
        public async Task<ActionResult<UserDto>> Register(RegisterDto model)
        {
            if (CheckEmailExistsAsync(model.Email).Result.Value)
                return new BadRequestObjectResult(new ApiResponse(400, "Email address is in use"));
            var User = new AppUser()
            {
                DisplayName = model.DisplayName,
                Email = model.Email,
                UserName = model.Email,
                PhoneNumber = model.PhoneNumber
            };
            var Result = await _userManager.CreateAsync(User, model.Password);
            if (!Result.Succeeded) return BadRequest(new ApiResponse(400));
            return Ok(new UserDto
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
                Token =await  _tokenServices.CreateTokenAsync(User, _userManager)
            });


        }
        [HttpPost("Login")]
        public async Task<ActionResult<UserDto>> Login(LoginDto model)
        {
            var User = await _userManager.FindByEmailAsync(model.Email);
            if (User == null) return Unauthorized(new ApiResponse(401));
            var Result = await _signInManager.CheckPasswordSignInAsync(User, model.Password , false);
            if (!Result.Succeeded) return Unauthorized(new ApiResponse(401));
            return Ok(new UserDto
            {
                DisplayName = User.DisplayName,
                Email = User.Email,
                Token = await _tokenServices.CreateTokenAsync(User, _userManager)
            });
        }
        [Authorize]
        [HttpGet("GetCurrentUser")]
        //baseUrl/api/Accounts/GetCurrentUser   
        public async Task<ActionResult<UserDto>> GetCurrentUser()
        {
            var Email = User.FindFirstValue(ClaimTypes.Email);
            var user = await _userManager.FindByEmailAsync(Email);
            var ReturnedObject =  new UserDto
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                Token = await _tokenServices.CreateTokenAsync(user, _userManager)
            };
            return Ok(ReturnedObject);
        }
        [Authorize]
        [HttpGet("Address")]
        public async Task<ActionResult<AddressDto>> GetCurrentUserAdress()
        {
            var user = await _userManager.FindUserWithAddressAsync(User);
            var mappedAddress= _mapper.Map<Address ,AddressDto>(user.Address);

            return Ok(mappedAddress);
        }
        [Authorize]
        [HttpPut("Address")]
        public async Task<ActionResult<AddressDto>> UpdateUserAddress([FromForm]AddressDto address)
        {
            var user = await _userManager.FindUserWithAddressAsync(User);
            var mappedAddress = _mapper.Map<AddressDto, Address>(address);
            mappedAddress.Id = user.Address.Id;
            user.Address = mappedAddress;
            var Result = await _userManager.UpdateAsync(user);
            if (Result.Succeeded) return Ok(address);
            return BadRequest(new ApiResponse(400));
        }
        [Authorize]
        [HttpGet("emailExists")]
        public async Task<ActionResult<bool>> CheckEmailExistsAsync([FromQuery] string email)
        {
            return await _userManager.FindByEmailAsync(email) is not null;
        }

    }
}
