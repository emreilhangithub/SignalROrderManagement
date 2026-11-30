using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.BasketDtos;
using SignalRWebUI.Dtos.MenuTableDtos;
using SignalRWebUI.Dtos.ProductDtos;
using System.Text;

namespace SignalRWebUI.Controllers
{
    [AllowAnonymous]
    public class MenuController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public MenuController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> Index(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var tableResponse = await client.GetAsync($"https://localhost:7253/api/MenuTables/{id}");
            if (!tableResponse.IsSuccessStatusCode)
                return RedirectToAction("CustomerTableList", "CustomerTable");

            var table = JsonConvert.DeserializeObject<ResultMenuTableDto>(await tableResponse.Content.ReadAsStringAsync());
            if (table == null) return RedirectToAction("CustomerTableList", "CustomerTable");

            var hasSelectedTable = int.TryParse(Request.Cookies["SelectedMenuTableId"], out var selectedTableId) && selectedTableId > 0;
            if (hasSelectedTable && selectedTableId != id)
            {
                TempData["CustomerTableError"] = "Başka bir masaya geçmeden önce mevcut masanızdan kalkın.";
                return RedirectToAction("CustomerTableList", "CustomerTable");
            }

            if (!hasSelectedTable)
            {
                if (table.Status)
                {
                    TempData["CustomerTableError"] = "Bu masa şu anda dolu. Lütfen başka bir masa seçin.";
                    return RedirectToAction("CustomerTableList", "CustomerTable");
                }

                var occupyResponse = await client.PostAsync($"https://localhost:7253/api/MenuTables/{id}/occupy", content: null);
                if (!occupyResponse.IsSuccessStatusCode)
                {
                    TempData["CustomerTableError"] = "Bu masa az önce başka bir müşteri tarafından seçildi.";
                    return RedirectToAction("CustomerTableList", "CustomerTable");
                }

                Response.Cookies.Append("SelectedMenuTableId", id.ToString(), new CookieOptions
                {
                    HttpOnly = true,
                    IsEssential = true,
                    SameSite = SameSiteMode.Lax,
                    Secure = Request.IsHttps
                });

                // Cookie aynı HTTP yanıtında ViewComponent tarafından okunamaz;
                // bir kez yönlendirerek menüyü seçili masa bilgisiyle yeniden yükle.
                return RedirectToAction(nameof(Index), new { id });
            }

            ViewBag.v = id;
            var responseMessage = await client.GetAsync("https://localhost:7253/api/Product/ProductListWithCategory");
            var jsonData = await responseMessage.Content.ReadAsStringAsync();
            var values = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData);
            return View(values);
        }



        [HttpPost]
        public async Task<IActionResult> AddBasket(int id)
        {
            if (!int.TryParse(Request.Cookies["SelectedMenuTableId"], out var menuTableId) || menuTableId <= 0)
            {
                return BadRequest("Ürün eklemeden önce lütfen bir masa seçin.");
            }

            var client = _httpClientFactory.CreateClient();
            var tableResponse = await client.GetAsync($"https://localhost:7253/api/MenuTables/{menuTableId}");
            if (!tableResponse.IsSuccessStatusCode)
            {
                Response.Cookies.Delete("SelectedMenuTableId");
                return BadRequest("Masa seçiminizin süresi dolmuş. Lütfen tekrar masa seçin.");
            }

            var tableJson = await tableResponse.Content.ReadAsStringAsync();
            var selectedTable = JsonConvert.DeserializeObject<ResultMenuTableDto>(tableJson);
            if (selectedTable == null || selectedTable.MenuTableID != menuTableId)
            {
                Response.Cookies.Delete("SelectedMenuTableId");
                return BadRequest("Masa seçiminiz geçersiz. Lütfen tekrar masa seçin.");
            }

            CreateBasketDto createBasketDto = new CreateBasketDto
            {
                ProductID = id,
                MenuTableID = menuTableId // Gelen MenuTableID burada kullanılıyor
            };

            var jsonData = JsonConvert.SerializeObject(createBasketDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7253/api/Basket", stringContent);

            if (responseMessage.IsSuccessStatusCode)
            {
                return Ok();
            }

            return StatusCode((int)responseMessage.StatusCode, "Ürün sepete eklenemedi. Lütfen tekrar deneyin.");
        }




    }
}
