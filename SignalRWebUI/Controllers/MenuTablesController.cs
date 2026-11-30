using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.MenuTableDtos;
using System.Text;
using QRCoder;
using System.Drawing;
using System.Drawing.Imaging;

namespace SignalRWebUI.Controllers
{
    public class MenuTablesController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IWebHostEnvironment _environment;
        public MenuTablesController(IHttpClientFactory httpClientFactory, IWebHostEnvironment environment)
        {
            _httpClientFactory = httpClientFactory;
            _environment = environment;
        }
        public async Task<IActionResult> Index()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7253/api/MenuTables");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(jsonData);
                if (values != null)
                {
                    foreach (var table in values.Where(x => !string.IsNullOrWhiteSpace(x.ImageUrl)))
                    {
                        var relativePath = table.ImageUrl!.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
                        if (!System.IO.File.Exists(Path.Combine(_environment.WebRootPath, relativePath)))
                            table.ImageUrl = null;
                    }
                }
                return View(values);
            }
            return View();
        }
        [HttpGet]
        public IActionResult CreateMenuTable()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> CreateMenuTable(CreateMenuTableDto createMenuTableDto)
        {
            createMenuTableDto.Status = false;
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(createMenuTableDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PostAsync("https://localhost:7253/api/MenuTables", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                var idText = await responseMessage.Content.ReadAsStringAsync();
                var menuTableId = 0;
                if (!int.TryParse(idText.Trim('"'), out menuTableId))
                {
                    var listResponse = await client.GetAsync("https://localhost:7253/api/MenuTables");
                    if (listResponse.IsSuccessStatusCode)
                    {
                        var tables = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(await listResponse.Content.ReadAsStringAsync()) ?? new();
                        menuTableId = tables.LastOrDefault(x => string.Equals(x.Name, createMenuTableDto.Name, StringComparison.OrdinalIgnoreCase))?.MenuTableID ?? 0;
                    }
                }
                if (menuTableId > 0)
                {
                    try
                    {
                        await GenerateQrCodeFile(menuTableId, client);
                    }
                    catch (Exception ex)
                    {
                        // Masa kaydı başarılıysa QR üretimindeki hata masa eklemeyi engellemez.
                        TempData["Error"] = $"Masa eklendi ancak QR oluşturulamadı: {ex.Message}";
                    }
                }
                return RedirectToAction("Index");
            }
            ViewBag.Error = $"Masa eklenemedi. API yanıtı: {await responseMessage.Content.ReadAsStringAsync()}";
            return View(createMenuTableDto);
        }
        public async Task<IActionResult> DeleteMenuTable(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.DeleteAsync($"https://localhost:7253/api/MenuTables/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        public async Task<IActionResult> GenerateQrCode(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await GenerateQrCodeFile(id, client);
            return RedirectToAction(nameof(Index));
        }

        private async Task GenerateQrCodeFile(int id, HttpClient client)
        {
            var get = await client.GetAsync($"https://localhost:7253/api/MenuTables/{id}");
            if (!get.IsSuccessStatusCode) return;
            var table = JsonConvert.DeserializeObject<UpdateMenuTableDto>(await get.Content.ReadAsStringAsync());
            if (table == null) return;
            var folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "MenuTables");
            Directory.CreateDirectory(folder);
            var fileName = $"table-{id}.png";
            var filePath = Path.Combine(folder, fileName);
            var qrGenerator = new QRCodeGenerator();
            QRCodeGenerator.QRCode squareCode = qrGenerator.CreateQrCode($"{Request.Scheme}://{Request.Host}/Menu/Index/{id}", QRCodeGenerator.ECCLevel.Q);
            using var bitmap = squareCode.GetGraphic(10);
            bitmap.Save(filePath, ImageFormat.Png);
            table.ImageUrl = $"/images/MenuTables/{fileName}";
            var content = new StringContent(JsonConvert.SerializeObject(table), Encoding.UTF8, "application/json");
            var updateResponse = await client.PutAsync("https://localhost:7253/api/MenuTables", content);
            if (!updateResponse.IsSuccessStatusCode) return;
        }
        [HttpGet]
        public async Task<IActionResult> UpdateMenuTable(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync($"https://localhost:7253/api/MenuTables/{id}");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<UpdateMenuTableDto>(jsonData);
                return View(values);
            }
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> UpdateMenuTable(UpdateMenuTableDto updateMenuTableDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateMenuTableDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var responseMessage = await client.PutAsync("https://localhost:7253/api/MenuTables/", stringContent);
            if (responseMessage.IsSuccessStatusCode)
            {
                return RedirectToAction("Index");
            }
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> TableListByStatus()
        {
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7253/api/MenuTables");
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
