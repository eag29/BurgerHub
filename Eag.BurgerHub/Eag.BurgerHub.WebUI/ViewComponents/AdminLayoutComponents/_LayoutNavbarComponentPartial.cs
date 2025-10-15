using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.ViewComponents.AdminLayoutComponents
{
    public class _LayoutNavbarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
