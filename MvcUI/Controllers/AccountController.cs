using System.Security.Claims;
using Business.Abstract;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.Dtos;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace MvcUI.Controllers
{
    public class AccountController : UiControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUserService _userService;

        public AccountController(IAuthService authService, IUserService userService)
        {
            _authService = authService;
            _userService = userService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl, bool limited = false)
        {
            if (limited) ModelState.AddModelError(string.Empty, "Too many attempts. Please wait a minute and try again.");
            ViewData["ReturnUrl"] = returnUrl;
            return View(new UserForLoginDto());
        }

        [EnableRateLimiting("login")]
        [HttpPost]
        public Task<IActionResult> Login(UserForLoginDto dto, string? returnUrl)
        {
            return SignInAsync(dto, () => _authService.Login(dto), returnUrl);
        }

        [HttpGet]
        public IActionResult Register(string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new UserForRegisterDto());
        }

        [EnableRateLimiting("login")]
        [HttpPost]
        public Task<IActionResult> Register(UserForRegisterDto dto, string? returnUrl)
        {
            return SignInAsync(dto, () => _authService.Register(dto), returnUrl);
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Events");
        }

        private async Task<IActionResult> SignInAsync(object dto, Func<IDataResult<User>> findUser, string? returnUrl)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(dto);

            var result = findUser();
            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return View(dto);
            }

            var user = result.Data!;
            var claims = _userService.GetClaims(user).Select(c => new Claim(ClaimTypes.Role, c.Name))
                .Append(new Claim(ClaimTypes.NameIdentifier, user.UserID.ToString()))
                .Append(new Claim(ClaimTypes.Name, user.UserName));
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(new ClaimsPrincipal(identity));

            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Events");
        }
    }
}
