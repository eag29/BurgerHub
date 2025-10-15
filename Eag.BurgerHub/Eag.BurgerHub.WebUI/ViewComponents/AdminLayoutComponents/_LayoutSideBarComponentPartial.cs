using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.ViewComponents.AdminLayoutComponents
{
    public class _LayoutSideBarComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
