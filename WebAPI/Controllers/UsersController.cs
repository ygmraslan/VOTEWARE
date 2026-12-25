using Business.Abstract;
using Core.Entities.Concrete;
using Entities.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Authorize(Roles = OperationClaim.Admin)]
    public class UsersController : ApiControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("getall")]
        [ProducesResponseType<List<UserDto>>(StatusCodes.Status200OK)]
        public IActionResult GetList()
        {
            return Respond(_userService.GetList());
        }

        [HttpGet("getbyId")]
        [ProducesResponseType<UserDto>(StatusCodes.Status200OK)]
        public IActionResult GetById(int userId)
        {
            return Respond(_userService.GetById(userId));
        }

        [HttpDelete("delete")]
        public IActionResult Delete(int userId)
        {
            return Respond(_userService.Delete(userId, CurrentUser));
        }
    }
}
