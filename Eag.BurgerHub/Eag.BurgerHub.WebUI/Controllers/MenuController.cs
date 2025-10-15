using Eag.BurgerHub.DtoLayer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class MenuController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public MenuController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7068/api/Menu");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultProductWithCategory>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> AddBasket(int id, int menuTableId)
        {
            if (menuTableId == 0)
            {
                return Json(new { succes = false, message = "Lütfen önce masa sseçiniz." });
            }
            CreateBasketDto dto = new CreateBasketDto()
            {
                ProductId = id,
                MenuTableId = menuTableId
            };

            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.GetAsync("https://localhost:7068/api/Menu");

            var client2 = _httpClientFactory.CreateClient();
            await client2.GetAsync("https://localhost:7068/api/MenuTables/ChangeMenuTableStatusToTrue?id=" + menuTableId);

            if (responseMessage.IsSuccessStatusCode)
            {
                return Json(new { succes = false, message = "Ürün başarıyla eklendi" });
            }
            return Json(new { succes = false, message = "Bir hata oluştu, lütfen tekrar deneyin" });
        }
    }
}
