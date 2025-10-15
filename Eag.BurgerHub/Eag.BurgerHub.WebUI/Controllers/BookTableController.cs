using Eag.BurgerHub.DtoLayer;
using Eag.BurgerHub.WebUI.Models;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Eag.BurgerHub.WebUI.Controllers
{
    public class BookTableController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public BookTableController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index()
        {
            HttpClient client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("https://localhost:7068/api/Contact");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            JArray item = JArray.Parse(responseBody);
            string value = item[0]["location"].ToString();
            ViewBag.location = value;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Index(CreateBookingDto dto)
        {
            var client = new HttpClient();
            HttpResponseMessage response = await client.GetAsync("https://localhost:7068/api/Contact");
            response.EnsureSuccessStatusCode();
            string responseBody = await response.Content.ReadAsStringAsync();
            JArray item = JArray.Parse(responseBody);
            string value = item[0]["location"].ToString();
            ViewBag.location = value;

            dto.Description = "abc";

            var client2 = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(dto);
            StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client2.PostAsync("https://localhost:7068/api/Booking",content);

            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index","Default");
            }
            else
            {
                ModelState.Clear();
                var errorContent = await responseMessage.Content.ReadAsStringAsync();
                List<ResultValidationErrorDto>? validationErros = JsonConvert.DeserializeObject<List<ResultValidationErrorDto>>(errorContent);
                foreach (var error in validationErros)
                {
                    ModelState.AddModelError(error.propertyName, error.errorMessage);
                }

                return View();
            }
        }
    }
}
