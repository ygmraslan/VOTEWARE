using Business.Abstract;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WebAPI.Security;

namespace WebAPI.Controllers
{
    [EnableRateLimiting("login")]
    public class AuthController : ApiControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;
        private readonly TokenService _tokenService;

        public AuthController(IAuthService authService, IUserService userService, TokenService tokenService)
        {
            _authService = authService;
            _userService = userService;
            _tokenService = tokenService;
        }

        [HttpPost("register")]
        [ProducesResponseType<AccessToken>(StatusCodes.Status200OK)]
        public IActionResult Register(UserForRegisterDto dto)
        {
            var result = _authService.Register(dto);
            return result.Success ? Ok(_tokenService.Create(result.Data!, [])) : Fail(result);
        }

        [HttpPost("login")]
        [ProducesResponseType<AccessToken>(StatusCodes.Status200OK)]
        public IActionResult Login(UserForLoginDto dto)
        {
            var result = _authService.Login(dto);
            return result.Success
                ? Ok(_tokenService.Create(result.Data!, _userService.GetClaims(result.Data!)))
                : Fail(result);
        }
    }
}
