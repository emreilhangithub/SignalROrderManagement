using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.BasketDtos;
using SignalRWebUI.Dtos.MenuTableDtos;

namespace SignalRWebUI.Controllers
{
    [AllowAnonymous]
    public class BasketsController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public BasketsController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index()
        {
            if (!int.TryParse(Request.Cookies["SelectedMenuTableId"], out var menuTableId) || menuTableId <= 0)
            {
                return RedirectToAction("CustomerTableList", "CustomerTable");
            }

            var client = _httpClientFactory.CreateClient();
            var tableResponse = await client.GetAsync($"https://localhost:7253/api/MenuTables/{menuTableId}");
            if (!tableResponse.IsSuccessStatusCode)
            {
                Response.Cookies.Delete("SelectedMenuTableId");
                return RedirectToAction("CustomerTableList", "CustomerTable");
            }

            var tableJson = await tableResponse.Content.ReadAsStringAsync();
            var table = JsonConvert.DeserializeObject<ResultMenuTableDto>(tableJson);
            if (table == null || table.MenuTableID != menuTableId)
            {
                Response.Cookies.Delete("SelectedMenuTableId");
                return RedirectToAction("CustomerTableList", "CustomerTable");
            }

            var responseMessage = await client.GetAsync("https://localhost:7253/api/Basket/BasketListByMenuTableWithProductName?id=" + menuTableId);
            var discountResponse = await client.GetAsync($"https://localhost:7253/api/Basket/DiscountSummary/{menuTableId}");
            if (discountResponse.IsSuccessStatusCode)
                ViewBag.DiscountSummary = JsonConvert.DeserializeObject<dynamic>(await discountResponse.Content.ReadAsStringAsync());
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultBasketDto>>(jsonData);
                return View(values ?? new List<ResultBasketDto>());
            }

            ViewBag.Error = "Sepet bilgisi alınamadı.";
            return View(new List<ResultBasketDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApplyCoupon(string couponCode)
        {
            if (!int.TryParse(Request.Cookies["SelectedMenuTableId"], out var menuTableId)) return RedirectToAction(nameof(Index));
            var client = _httpClientFactory.CreateClient();
            var content = new StringContent(JsonConvert.SerializeObject(new { code = couponCode }), System.Text.Encoding.UTF8, "application/json");
            var response = await client.PostAsync($"https://localhost:7253/api/Basket/ApplyDiscount/{menuTableId}", content);
            TempData[response.IsSuccessStatusCode ? "BasketSuccess" : "BasketError"] = response.IsSuccessStatusCode ? "Kupon uygulandı." : (await response.Content.ReadAsStringAsync()).Trim('"');
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> DeleteBasket(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7253/api/Basket/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<IActionResult> ChangeCount(int id, decimal change)
        {
            var client = _httpClientFactory.CreateClient();
            await client.PatchAsync($"https://localhost:7253/api/Basket/{id}/count",
                new StringContent(JsonConvert.SerializeObject(new { Change = change }), System.Text.Encoding.UTF8, "application/json"));
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CompleteOrder()
        {
            if (!int.TryParse(Request.Cookies["SelectedMenuTableId"], out var menuTableId) || menuTableId <= 0)
            {
                TempData["BasketError"] = "Sipariş vermeden önce lütfen bir masa seçin.";
                return RedirectToAction(nameof(Index));
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync(
                $"https://localhost:7253/api/Basket/CompleteOrder/{menuTableId}", content: null);

            if (response.IsSuccessStatusCode)
            {
                TempData["BasketSuccess"] = "Siparişiniz alındı. Teşekkür ederiz.";
                return RedirectToAction(nameof(Index));
            }

            var error = await response.Content.ReadAsStringAsync();
            TempData["BasketError"] = string.IsNullOrWhiteSpace(error)
                ? "Sipariş oluşturulamadı. Lütfen tekrar deneyin."
                : error.Trim('"');
            return RedirectToAction(nameof(Index));
        }
    }
}
