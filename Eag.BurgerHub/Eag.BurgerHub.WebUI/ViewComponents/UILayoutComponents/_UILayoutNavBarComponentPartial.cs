using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.ViewComponents.UILayoutComponents
{
    public class _UILayoutNavBarComponentPartial: ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
