using System.Security.Claims;
using Core.Entities.Concrete;
using Core.Utilities.Results;
using Entities.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MvcUI.Controllers
{
    public abstract class UiControllerBase : Controller
    {
        /// <summary>Yalnızca [Authorize] olan işlemlerde kullanılır.</summary>
        protected CurrentUser CurrentUser => OptionalUser!;

        protected CurrentUser? OptionalUser =>
            int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var userId)
                ? new CurrentUser(userId, User.IsInRole(OperationClaim.Admin))
                : null;

        /// <summary>Sonucu bir sonraki sayfada gösterir. Kayıt yoksa veya yetki yoksa hata sayfası döner.</summary>
        protected IActionResult Finish(Core.Utilities.Results.IResult result, string action, object? routeValues = null)
        {
            if (result.Error == ErrorType.NotFound) return NotFound();
            if (result.Error == ErrorType.Forbidden) return StatusCode(StatusCodes.Status403Forbidden);

            TempData[result.Success ? "Success" : "Error"] = result.Message;
            return RedirectToAction(action, "Events", routeValues);
        }
    }
}
