using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.MenuTableDtos;
using System.Net.Http;

namespace SignalRWebUI.Controllers
{
    [AllowAnonymous]
    public class CustomerTableController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CustomerTableController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> CustomerTableList()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7253/api/MenuTables");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(jsonData);
                values ??= new List<ResultMenuTableDto>();

                if (int.TryParse(Request.Cookies["SelectedMenuTableId"], out var selectedTableId))
                {
                    var selectedTable = values.FirstOrDefault(table => table.MenuTableID == selectedTableId);
                    if (selectedTable == null)
                    {
                        Response.Cookies.Delete("SelectedMenuTableId");
                    }
                    else if (!selectedTable.Status)
                    {
                        // Önceki akışta masa yalnızca sepete ürün eklenince dolu oluyordu.
                        // Mevcut seçimi, atomik API işlemiyle yeni oturum kuralına taşı.
                        var occupyResponse = await client.PostAsync(
                            $"https://localhost:7253/api/MenuTables/{selectedTableId}/occupy", content: null);
                        if (occupyResponse.IsSuccessStatusCode)
                        {
                            selectedTable.Status = true;
                            ViewBag.SelectedMenuTableID = selectedTableId;
                        }
                        else
                        {
                            Response.Cookies.Delete("SelectedMenuTableId");
                            TempData["CustomerTableError"] = "Seçili masa artık müsait değil. Lütfen başka bir masa seçin.";
                        }
                    }
                    else
                    {
                        ViewBag.SelectedMenuTableID = selectedTableId;
                    }
                }
                else
                {
                    Response.Cookies.Delete("SelectedMenuTableId");
                }

                return View(values);
            }
            ViewBag.Error = "Masa listesi alınamadı. Lütfen daha sonra tekrar deneyin.";
            return View(new List<ResultMenuTableDto>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SelectTable(int id)
        {
            var client = _httpClientFactory.CreateClient();

            if (int.TryParse(Request.Cookies["SelectedMenuTableId"], out var currentTableId) && currentTableId > 0)
            {
                if (currentTableId == id)
                {
                    return RedirectToAction("Index", "Menu", new { id = currentTableId });
                }

                TempData["CustomerTableError"] = "Başka bir masa seçmeden önce mevcut masanızdan kalkın.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            var response = await client.GetAsync($"https://localhost:7253/api/MenuTables/{id}");
            if (!response.IsSuccessStatusCode)
            {
                TempData["CustomerTableError"] = "Masa bilgisi alınamadı. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var table = JsonConvert.DeserializeObject<ResultMenuTableDto>(jsonData);
            if (table == null || table.MenuTableID != id)
            {
                TempData["CustomerTableError"] = "Seçtiğiniz masa bulunamadı.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            if (table.Status)
            {
                TempData["CustomerTableError"] = "Bu masa şu anda dolu. Lütfen boş bir masa seçin.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            var occupyResponse = await client.PostAsync($"https://localhost:7253/api/MenuTables/{id}/occupy", content: null);
            if (occupyResponse.StatusCode == System.Net.HttpStatusCode.Conflict)
            {
                TempData["CustomerTableError"] = "Bu masa az önce başka bir müşteri tarafından seçildi. Lütfen başka bir masa seçin.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            if (!occupyResponse.IsSuccessStatusCode)
            {
                TempData["CustomerTableError"] = "Masa seçilemedi. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(CustomerTableList));
            }

            Response.Cookies.Append("SelectedMenuTableId", table.MenuTableID.ToString(), new CookieOptions
            {
                HttpOnly = true,
                IsEssential = true,
                SameSite = SameSiteMode.Lax,
                Secure = Request.IsHttps
            });

            return RedirectToAction("Index", "Menu", new { id = table.MenuTableID });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LeaveTable()
        {
            if (!int.TryParse(Request.Cookies["SelectedMenuTableId"], out var menuTableId) || menuTableId <= 0)
            {
                return RedirectToAction(nameof(CustomerTableList));
            }

            var client = _httpClientFactory.CreateClient();
            try
            {
                var tableResponse = await client.GetAsync($"https://localhost:7253/api/MenuTables/{menuTableId}");
                if (!tableResponse.IsSuccessStatusCode)
                {
                    TempData["CustomerTableError"] = "Masa doğrulanamadı; masa seçiminiz korunuyor. Lütfen tekrar deneyin.";
                    return RedirectToAction(nameof(CustomerTableList));
                }

                var tableJson = await tableResponse.Content.ReadAsStringAsync();
                var table = JsonConvert.DeserializeObject<ResultMenuTableDto>(tableJson);
                if (table == null || table.MenuTableID != menuTableId)
                {
                    Response.Cookies.Delete("SelectedMenuTableId");
                    TempData["CustomerTableError"] = "Seçili masa bulunamadı. Lütfen yeniden masa seçin.";
                    return RedirectToAction(nameof(CustomerTableList));
                }

                var basketResponse = await client.GetAsync(
                    $"https://localhost:7253/api/Basket/BasketListByMenuTableWithProductName?id={menuTableId}");
                if (!basketResponse.IsSuccessStatusCode)
                {
                    TempData["CustomerTableError"] = "Sepet temizlenemedi; masa seçiminiz korunuyor. Lütfen tekrar deneyin.";
                    return RedirectToAction(nameof(CustomerTableList));
                }

                var basketJson = await basketResponse.Content.ReadAsStringAsync();
                var basketItems = JsonConvert.DeserializeObject<List<SignalRWebUI.Dtos.BasketDtos.ResultBasketDto>>(basketJson)
                                  ?? new List<SignalRWebUI.Dtos.BasketDtos.ResultBasketDto>();

                foreach (var basketItem in basketItems.Where(item => item.MenuTableID == menuTableId))
                {
                    var deleteResponse = await client.DeleteAsync($"https://localhost:7253/api/Basket/{basketItem.BasketID}");
                    if (!deleteResponse.IsSuccessStatusCode)
                    {
                        TempData["CustomerTableError"] = "Sepet tamamen temizlenemedi; masa seçiminiz korunuyor. Lütfen tekrar deneyin.";
                        return RedirectToAction(nameof(CustomerTableList));
                    }
                }

                var discountResponse = await client.DeleteAsync($"https://localhost:7253/api/Basket/Discount/{menuTableId}");
                if (!discountResponse.IsSuccessStatusCode)
                {
                    TempData["CustomerTableError"] = "Sepet indirimi temizlenemedi; masa seçiminiz korunuyor. Lütfen tekrar deneyin.";
                    return RedirectToAction(nameof(CustomerTableList));
                }

                var statusResponse = await client.PostAsync(
                    $"https://localhost:7253/api/MenuTables/{menuTableId}/release", content: null);
                if (!statusResponse.IsSuccessStatusCode)
                {
                    TempData["CustomerTableError"] = "Masa durumu güncellenemedi. Lütfen tekrar deneyin.";
                    return RedirectToAction(nameof(CustomerTableList));
                }

                Response.Cookies.Delete("SelectedMenuTableId");
                return RedirectToAction(nameof(CustomerTableList));
            }
            catch (HttpRequestException)
            {
                TempData["CustomerTableError"] = "Sunucuya ulaşılamadı; masa seçiminiz korunuyor. Lütfen tekrar deneyin.";
                return RedirectToAction(nameof(CustomerTableList));
            }
        }
    }
}
