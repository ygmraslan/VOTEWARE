using System.Security.Claims;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public abstract class ApiControllerBase : ControllerBase
    {
        /// <summary>Yalnızca [Authorize] olan işlemlerde kullanılır.</summary>
        protected CurrentUser CurrentUser => OptionalUser!;

        protected CurrentUser? OptionalUser =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
                ? new CurrentUser(userId, User.IsInRole(OperationClaim.Admin))
                : null;

        protected IActionResult Respond(Core.Utilities.Results.IResult result)
        {
            return result.Success ? Ok(new { result.Message }) : Fail(result);
        }

        protected IActionResult Respond<T>(IDataResult<T> result)
        {
            return result.Success ? Ok(result.Data) : Fail(result);
        }

        protected ObjectResult Fail(Core.Utilities.Results.IResult result)
        {
            return Problem(detail: result.Message, statusCode: result.Error switch
            {
                ErrorType.NotFound => StatusCodes.Status404NotFound,
                ErrorType.Forbidden => StatusCodes.Status403Forbidden,
                _ => StatusCodes.Status400BadRequest
            });
        }
    }
}
