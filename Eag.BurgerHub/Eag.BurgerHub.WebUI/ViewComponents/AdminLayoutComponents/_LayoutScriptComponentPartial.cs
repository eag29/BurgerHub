using Microsoft.AspNetCore.Mvc;

namespace Eag.BurgerHub.WebUI.ViewComponents.AdminLayoutComponents
{
    public class _LayoutScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
