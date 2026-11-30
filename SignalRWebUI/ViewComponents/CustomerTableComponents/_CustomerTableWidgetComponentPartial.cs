using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.MenuTableDtos;
using SignalRWebUI.Models;

namespace SignalRWebUI.ViewComponents.CustomerTableComponents
{
    public class _CustomerTableWidgetComponentPartial : ViewComponent
    {
        private const string SelectedTableCookieName = "SelectedMenuTableId";
        private const string MenuTablesApiUrl = "https://localhost:7253/api/MenuTables";
        private readonly IHttpClientFactory _httpClientFactory;

        public _CustomerTableWidgetComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var model = new CustomerTableWidgetViewModel();
            var selectedTableCookie = HttpContext.Request.Cookies[SelectedTableCookieName];

            if (!int.TryParse(selectedTableCookie, out var tableId) || tableId <= 0)
            {
                return View(model);
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var response = await client.GetAsync($"{MenuTablesApiUrl}/{tableId}");
                if (!response.IsSuccessStatusCode)
                {
                    HttpContext.Response.Cookies.Delete(SelectedTableCookieName);
                    return View(model);
                }

                var jsonData = await response.Content.ReadAsStringAsync();
                var table = JsonConvert.DeserializeObject<ResultMenuTableDto>(jsonData);
                if (table == null || table.MenuTableID != tableId || string.IsNullOrWhiteSpace(table.Name))
                {
                    HttpContext.Response.Cookies.Delete(SelectedTableCookieName);
                    return View(model);
                }

                model.MenuTableID = table.MenuTableID;
                model.TableName = table.Name;
            }
            catch (HttpRequestException)
            {
                // API geçici olarak erişilemiyorsa müşteri widget'ı sayfanın açılmasını engellemesin.
                HttpContext.Response.Cookies.Delete(SelectedTableCookieName);
            }

            return View(model);
        }
    }
}
