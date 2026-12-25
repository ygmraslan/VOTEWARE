using Microsoft.AspNetCore.Mvc;

namespace MvcUI.Controllers
{
    public class HomeController : Controller
    {
        [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None)]
        public IActionResult Error(int? code)
        {
            return View(code);
        }
    }
}
