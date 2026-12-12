using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.DiscountDtos;
using SignalRWebUI.Dtos.ProductDtos;
using SignalRWebUI.Dtos.CategoryDtos;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Text;

namespace SignalRWebUI.Controllers
{
    public class DiscountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public DiscountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var responseMessage = await client.GetAsync("api/Discount");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultDiscountDto>>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> CreateDiscount()
        {
            await LoadOptions();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateDiscount(CreateDiscountDto createDiscountDto)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var jsonData = JsonConvert.SerializeObject(createDiscountDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("api/Discount", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            await LoadOptions();
            return View(createDiscountDto);
        }
        public async Task<IActionResult> DeleteDiscount(int id)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var responseMessage = await client.DeleteAsync($"api/Discount/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> UpdateDiscount(int id)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var responseMessage = await client.GetAsync($"api/Discount/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateDiscountDto>(jsonData);
                await LoadOptions();
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateDiscount(UpdateDiscountDto updateDiscountDto)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var jsonData = JsonConvert.SerializeObject(updateDiscountDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("api/Discount/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            ViewBag.Error = await responseMessage.Content.ReadAsStringAsync();
            await LoadOptions();
            return View(updateDiscountDto);
        }

        private async Task LoadOptions()
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            var categories = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(
                await (await client.GetAsync("api/Category")).Content.ReadAsStringAsync()) ?? new();
            var products = JsonConvert.DeserializeObject<List<ResultProductDto>>(
                await (await client.GetAsync("api/Product")).Content.ReadAsStringAsync()) ?? new();
            ViewBag.Categories = categories.Select(x => new SelectListItem(x.CategoryName, x.CategoryID.ToString())).ToList();
            ViewBag.Products = products.Select(x => new SelectListItem(x.ProductName, x.ProductID.ToString())).ToList();
        }

        public async Task<IActionResult> ChangeStatusToTrue(int id)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            await client.GetAsync($"api/Discount/ChangeStatusToTrue/{id}");
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> ChangeStatusToFalse(int id)
        {
            var client = _httpClientFactory.CreateClient("SignalRApi");
            await client.GetAsync($"api/Discount/ChangeStatusToFalse/{id}");
            return RedirectToAction("Index");
        }
    }
}
