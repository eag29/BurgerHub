using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult NotFound404Page()
        {
            return View();
        }
    }
}
