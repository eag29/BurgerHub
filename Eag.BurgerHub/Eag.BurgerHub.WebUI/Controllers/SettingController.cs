using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.EntityLayer.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class SettingController : Controller
    {
        private readonly UserManager<AppUser> _userManager;

        public SettingController(UserManager<AppUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var values = await _userManager.FindByNameAsync(User.Identity.Name);
            UserEditDto dto = new UserEditDto();
            dto.Name = values.Name;
            dto.Surname = values.Surname;
            dto.Username = values.UserName;
            dto.Mail = values.Email;
            return View(dto);
        }
        [HttpPost]
        public async Task<IActionResult> Index(UserEditDto dto)
        {
            if (dto.Password == dto.ConfirmPassword)
            {
                var user = await _userManager.FindByNameAsync(User.Identity.Name);
                user.Name = dto.Name;
                user.Surname = dto.Surname;
                user.UserName = dto.Username;
                user.Email = dto.Mail;
                user.PasswordHash = _userManager.PasswordHasher.HashPassword(user, dto.Password);
                await _userManager.UpdateAsync(user);
                return RedirectToAction("Index", "Category");
            }
            return View(dto);
        }
    }
}
