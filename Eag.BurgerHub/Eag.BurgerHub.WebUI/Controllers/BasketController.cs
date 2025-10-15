using Eag.BurgerHub.DtoLayer;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class BasketController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BasketController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(int id)
        {
            TempData["tableId"] = id;
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7068/api/Basket/BasketListByMenuTableWithPrdouctName?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultBasketDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        public async Task<IActionResult> DeleteBsket(int id, int tableId)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7068/api/About/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index", new { id = tableId });
            }
            return NoContent();
        }
        public async Task<IActionResult> CompleteOrder(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7068/api/ABasket/DeleteBasketByMenuTable/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var client2 = _httpClientFactory.CreateClient();
                await client2.GetAsync($"https://localhost:7068/api/MenuTables/ChangeMenuTableStatusToFalse?id=" + id);

                return RedirectToAction("CustomerTableList/CustomerTable");
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ApplyCoupon([FromBody] string CouponCode, int id)
        {
            if (string.IsNullOrEmpty(CouponCode))
            {
                return Json(new { succes = false, message = "Kupon kodu boş olamaz" });
            }

            decimal discount = 0;
            if (CouponCode == "INDIRIM10")
            {
                discount = 10;
            }
            else if (CouponCode == "INDIRIM20")
            {
                discount = 20;
            }
            else
            {
                return Json(new { succes = false, message = "Geçersiz kupon kodu." });
            }

            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7068/api/Basket/TotalPriceBasketByMenuTableId/{id}");

            if (!responseMessage.IsSuccessStatusCode)
            {
                return Json(new { succes = false, message = "Sepet Toplamı Alınamadı." });
            }

            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            decimal basketTotalPrice = JsonConvert.DeserializeObject<decimal>(jsonData);

            decimal basketTotalPriceWithDiscount = basketTotalPrice - (basketTotalPrice * discount / 100);
            decimal tax = (basketTotalPriceWithDiscount / 100) * 10;
            decimal basketTotalPriceWithTax = basketTotalPriceWithDiscount + tax;

            return Json(new
            {
                succes = true,
                discount = discount,
                totalPrice = basketTotalPriceWithDiscount,
                tax = tax,
                totalPriceWithTax = basketTotalPriceWithTax
            });
        }
    }
}
