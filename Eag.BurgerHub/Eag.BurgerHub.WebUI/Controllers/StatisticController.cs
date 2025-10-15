using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class StatisticController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
