using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using SignalRWebUI.Dtos.OrderDetailDtos;
using SignalRWebUI.Dtos.MenuTableDtos;
using SignalRWebUI.Dtos.OrderDtos;
using SignalRWebUI.Dtos.OrderStatusDtos;
using SignalRWebUI.Dtos.ProductDtos;
using SignalRWebUI.Dtos.DiscountDtos;
using SignalRWebUI.Models;
using System.Text;

namespace SignalRWebUI.Controllers
{
    public class OrdersController : Controller
    {
        private const string ApiUrl = "https://localhost:7253/api/Orders";
        private const string MenuTablesApiUrl = "https://localhost:7253/api/MenuTables";
        private const string OrderStatusesApiUrl = "https://localhost:7253/api/OrderStatuses";
        private const string ProductsApiUrl = "https://localhost:7253/api/Product/ProductListWithCategory";
        private const string OrderDetailsApiUrl = "https://localhost:7253/api/OrderDetail";
        private readonly IHttpClientFactory _httpClientFactory;

        public OrdersController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IActionResult> Index(
            string? search,
            int? orderStatusId,
            DateTime? dateFrom,
            DateTime? dateTo,
            string? sortBy,
            int page = 1,
            bool allDates = false)
        {
            if (!allDates && !dateFrom.HasValue && !dateTo.HasValue &&
                !Request.Query.ContainsKey("dateFrom") && !Request.Query.ContainsKey("dateTo"))
            {
                dateFrom = DateTime.Today;
                dateTo = DateTime.Today;
            }

            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(ApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.Error = "Siparişler alınamadı.";
                return View(new OrdersIndexViewModel());
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var allOrders = JsonConvert.DeserializeObject<List<ResultOrdersDto>>(jsonData) ?? new List<ResultOrdersDto>();
            var tableResponse = await client.GetAsync(MenuTablesApiUrl);
            var tableOptions = new List<string>();
            if (tableResponse.IsSuccessStatusCode)
            {
                var tablesJson = await tableResponse.Content.ReadAsStringAsync();
                var tables = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(tablesJson) ?? new List<ResultMenuTableDto>();
                tableOptions.AddRange(tables
                    .Select(table => table.Name)
                    .Where(tableName => !string.IsNullOrWhiteSpace(tableName)));
            }
            tableOptions.AddRange(allOrders
                .Select(order => order.MenuTableName)
                .Where(tableName => !string.IsNullOrWhiteSpace(tableName)));
            tableOptions = tableOptions
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(tableName => tableName)
                .ToList();

            var statusOptions = await GetOrderStatusesAsync(client);
            if (statusOptions.Count == 0)
            {
                ViewBag.Error = "Sipariş durumları alınamadı.";
            }

            IEnumerable<ResultOrdersDto> filteredOrders = allOrders;
            if (!string.IsNullOrWhiteSpace(search))
            {
                filteredOrders = filteredOrders.Where(order =>
                    string.Equals(order.MenuTableName, search, StringComparison.OrdinalIgnoreCase));
            }

            if (orderStatusId.HasValue)
            {
                filteredOrders = filteredOrders.Where(order => order.OrderStatusID == orderStatusId.Value);
            }

            if (dateFrom.HasValue)
            {
                filteredOrders = filteredOrders.Where(order => order.OrderDate.Date >= dateFrom.Value.Date);
            }

            if (dateTo.HasValue)
            {
                filteredOrders = filteredOrders.Where(order => order.OrderDate.Date <= dateTo.Value.Date);
            }

            var sort = sortBy?.ToLowerInvariant() switch
            {
                "date-asc" => "date-asc",
                "amount-asc" => "amount-asc",
                "amount-desc" => "amount-desc",
                _ => "date-desc"
            };

            filteredOrders = sort switch
            {
                "date-asc" => filteredOrders.OrderBy(order => order.OrderDate),
                "amount-asc" => filteredOrders.OrderBy(order => order.TotalPrice),
                "amount-desc" => filteredOrders.OrderByDescending(order => order.TotalPrice),
                _ => filteredOrders.OrderByDescending(order => order.OrderDate)
            };

            var matchingOrders = filteredOrders.ToList();
            const int pageSize = 10;
            var totalPages = Math.Max(1, (int)Math.Ceiling(matchingOrders.Count / (double)pageSize));
            var currentPage = Math.Clamp(page, 1, totalPages);
            var model = new OrdersIndexViewModel
            {
                Orders = matchingOrders.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList(),
                TableOptions = tableOptions,
                StatusOptions = statusOptions,
                Search = search,
                OrderStatusID = orderStatusId,
                DateFrom = dateFrom,
                DateTo = dateTo,
                AllDates = !dateFrom.HasValue && !dateTo.HasValue,
                SortBy = sort,
                CurrentPage = currentPage,
                TotalPages = totalPages,
                MatchingOrderCount = matchingOrders.Count,
                OpenOrderCount = allOrders.Count(order => order.OrderStatusID != 4 && order.OrderStatusID != 5),
                MatchingTotalAmount = matchingOrders.Sum(order => order.TotalPrice)
            };

            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> CreateOrders()
        {
            var client = _httpClientFactory.CreateClient();
            var statusOptions = await GetOrderStatusesAsync(client);
            var model = new CreateOrderViewModel
            {
                Order = new CreateOrdersDto { OrderStatusID = 1, OrderDate = DateTime.Now },
                OrderDetails = new List<CreateOrderDetailLineViewModel> { new() { Count = 1 } },
                Products = await GetProductsAsync(client)
            };
            await LoadMenuTablesAsync();
            SetOrderStatuses(statusOptions, model.Order.OrderStatusID);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrders(CreateOrderViewModel model, string? action)
        {
            var client = _httpClientFactory.CreateClient();
            // Yeni siparişler daima Sipariş Alındı durumunda ve sunucu saatinde oluşturulur.
            model.Order.OrderStatusID = 1;
            model.Order.OrderDate = DateTime.Now;
            model.OrderDetails ??= new List<CreateOrderDetailLineViewModel>();
            var selectedLines = model.OrderDetails
                .Where(line => line.ProductID > 0 && line.Count > 0)
                .ToList();
            var products = await GetProductsAsync(client);

            if (selectedLines.Count == 0 || selectedLines.Count != model.OrderDetails.Count)
            {
                ModelState.AddModelError(string.Empty, "Her ürün satırında ürün seçin ve adet değerini 1 veya daha yüksek girin.");
            }

            var selectedProductIds = selectedLines.Select(line => line.ProductID).Distinct().ToHashSet();
            var selectedProducts = products.Where(product => selectedProductIds.Contains(product.ProductID)).ToList();
            if (selectedProducts.Count != selectedProductIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Seçilen ürünlerden biri bulunamadı veya satışta değil.");
            }

            if (!ModelState.IsValid)
            {
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }

            var productById = selectedProducts.ToDictionary(product => product.ProductID);
            var subtotal = selectedLines.Sum(line => productById[line.ProductID].Price * line.Count);
            var discount = (ResultDiscountDto?)null;
            if (!string.IsNullOrWhiteSpace(model.CouponCode))
            {
                var discountResponse = await client.GetAsync("https://localhost:7253/api/Discount");
                var discounts = JsonConvert.DeserializeObject<List<ResultDiscountDto>>(await discountResponse.Content.ReadAsStringAsync()) ?? new();
                discount = discounts.FirstOrDefault(x => x.Status && string.Equals(x.Code, model.CouponCode.Trim(), StringComparison.OrdinalIgnoreCase));
                if (discount == null) ModelState.AddModelError(string.Empty, "Geçersiz veya pasif kupon kodu.");
                else if (discount.StartDate.HasValue && discount.StartDate > DateTime.Now || discount.EndDate.HasValue && discount.EndDate < DateTime.Now) ModelState.AddModelError(string.Empty, "Kuponun geçerlilik tarihi dolmuş.");
                else if (discount.UsageLimit.HasValue && discount.UsedCount >= discount.UsageLimit) ModelState.AddModelError(string.Empty, "Kupon kullanım limitine ulaşmış.");
                else if (subtotal < (discount.MinimumCartAmount ?? 0)) ModelState.AddModelError(string.Empty, $"Bu kupon için minimum sepet tutarı {discount.MinimumCartAmount:N2} ₺ olmalıdır.");
            }
            if (!ModelState.IsValid) { model.Products = products; await LoadMenuTablesAsync(model.Order.MenuTableID); await LoadOrderStatusesAsync(1); return View(model); }
            var eligible = discount == null ? 0 : selectedLines.Where(line => (!discount.ProductID.HasValue || line.ProductID == discount.ProductID) && (!discount.CategoryID.HasValue || productById[line.ProductID].CategoryID == discount.CategoryID)).Sum(line => productById[line.ProductID].Price * line.Count);
            if (discount != null && (discount.ProductID.HasValue || discount.CategoryID.HasValue) && eligible <= 0) { ModelState.AddModelError(string.Empty, "Kuponun geçerli olduğu ürün siparişte bulunmuyor."); model.Products = products; await LoadMenuTablesAsync(model.Order.MenuTableID); await LoadOrderStatusesAsync(1); return View(model); }
            var discountAmount = discount == null ? 0 : (discount.DiscountType == "Fixed" ? Math.Min(discount.CouponAmount ?? 0, eligible == 0 ? subtotal : eligible) : (eligible == 0 ? subtotal : eligible) * (discount.CouponAmount ?? 0) / 100m);
            var discountedSubtotal = subtotal - discountAmount; var vat = discountedSubtotal * .10m;
            model.Order.SubTotal = subtotal; model.Order.DiscountID = discount?.DiscountID; model.Order.DiscountCode = discount?.Code; model.Order.DiscountAmount = discountAmount; model.Order.VatRate = 10; model.Order.VatAmount = vat; model.Order.TotalPrice = discountedSubtotal + vat;
            if (string.Equals(action, "applyCoupon", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.CouponMessage = discount == null ? "Kupon uygulanmadı." : $"Kupon uygulandı: -{discountAmount:N2} ₺";
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(1);
                return View(model);
            }
            var jsonData = JsonConvert.SerializeObject(model.Order);
            using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PostAsync(ApiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                var orderIdJson = await response.Content.ReadAsStringAsync();
                if (int.TryParse(orderIdJson, out var orderId))
                {
                    foreach (var line in selectedLines)
                    {
                        var product = productById[line.ProductID];
                        var gross = product.Price * line.Count;
                        var eligibleLine = discount == null || (!discount.ProductID.HasValue || line.ProductID == discount.ProductID) && (!discount.CategoryID.HasValue || product.CategoryID == discount.CategoryID);
                        var lineDiscount = eligibleLine && eligible > 0 ? discountAmount * gross / eligible : 0;
                        var detail = new
                        {
                            ProductID = line.ProductID,
                            Count = line.Count,
                            UnitPrice = product.Price,
                            TotalPrice = gross - lineDiscount,
                            GrossTotalPrice = gross,
                            DiscountAmount = lineDiscount,
                            OrderID = orderId
                        };
                        using var detailContent = new StringContent(
                            JsonConvert.SerializeObject(detail), Encoding.UTF8, "application/json");
                        var detailResponse = await client.PostAsync(OrderDetailsApiUrl, detailContent);
                        if (!detailResponse.IsSuccessStatusCode)
                        {
                            // Detaylar kısmen kaydedilirse sipariş başlığını silerek yarım siparişi temizle.
                            await client.DeleteAsync($"{ApiUrl}/{orderId}");
                            ViewBag.Error = "Ürün detayları kaydedilemedi. Sipariş oluşturma işlemi geri alındı; tekrar deneyin.";
                            model.Products = products;
                            await LoadMenuTablesAsync(model.Order.MenuTableID);
                            await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                            return View(model);
                        }
                    }

                    return RedirectToAction(nameof(Index));
                }

                ViewBag.Error = "Sipariş oluşturuldu ancak API sipariş numarasını döndürmedi; ürün detayları kaydedilemedi.";
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }

            ViewBag.Error = "Sipariş oluşturulamadı.";
            if (response.Content != null)
            {
                var apiError = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(apiError))
                {
                    ViewBag.Error = apiError.Trim('"');
                }
            }
            model.Products = products;
            await LoadMenuTablesAsync(model.Order.MenuTableID);
            await LoadOrderStatusesAsync(model.Order.OrderStatusID);
            return View(model);
        }

        private async Task<List<ResultProductDto>> GetProductsAsync(HttpClient client, bool includeInactive = false)
        {
            var response = await client.GetAsync(ProductsApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                return new List<ResultProductDto>();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var products = JsonConvert.DeserializeObject<List<ResultProductDto>>(jsonData) ?? new List<ResultProductDto>();
            return products
                .Where(product => includeInactive || product.ProductStatus)
                .OrderBy(product => product.ProductName)
                .ToList();
        }

        private async Task<List<ResultOrderDetailsDto>> GetOrderDetailsAsync(HttpClient client, int orderId)
        {
            var response = await client.GetAsync($"{OrderDetailsApiUrl}/ByOrder/{orderId}");
            if (!response.IsSuccessStatusCode)
            {
                return new List<ResultOrderDetailsDto>();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultOrderDetailsDto>>(jsonData) ?? new List<ResultOrderDetailsDto>();
        }

        [HttpGet]
        public async Task<IActionResult> UpdateOrders(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync($"{ApiUrl}/{id}");
            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var order = JsonConvert.DeserializeObject<UpdateOrdersDto>(jsonData);
            if (order == null)
            {
                return NotFound();
            }

            var details = await GetOrderDetailsAsync(client, id);
            var model = new UpdateOrderViewModel
            {
                Order = order,
                CouponCode = order.DiscountCode,
                OrderDetails = details.Select(detail => new CreateOrderDetailLineViewModel
                {
                    OrderDetailID = detail.OrderDetailID,
                    ProductID = detail.ProductID,
                    Count = detail.Count
                }).ToList(),
                Products = await GetProductsAsync(client, includeInactive: true)
            };
            if (model.OrderDetails.Count == 0)
            {
                model.OrderDetails.Add(new CreateOrderDetailLineViewModel { Count = 1 });
            }

            await LoadMenuTablesAsync(order.MenuTableID);
            await LoadOrderStatusesAsync(order.OrderStatusID);
            ViewBag.Error = TempData["Error"];
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateOrders(UpdateOrderViewModel model, string? action)
        {
            var client = _httpClientFactory.CreateClient();
            model.OrderDetails ??= new List<CreateOrderDetailLineViewModel>();
            var existingDetails = await GetOrderDetailsAsync(client, model.Order.OrderID);
            var products = await GetProductsAsync(client, includeInactive: true);
            var validLines = model.OrderDetails.Where(line => line.ProductID > 0 && line.Count > 0).ToList();
            var existingIds = existingDetails.Select(detail => detail.OrderDetailID).ToHashSet();
            var submittedIds = validLines.Where(line => line.OrderDetailID > 0).Select(line => line.OrderDetailID).ToList();

            if (validLines.Count == 0 || validLines.Count != model.OrderDetails.Count)
            {
                ModelState.AddModelError(string.Empty, "Siparişte en az bir ürün bulunmalı; her ürün için ürün ve geçerli adet seçin.");
            }
            if (submittedIds.Count != submittedIds.Distinct().Count() || submittedIds.Any(id => !existingIds.Contains(id)))
            {
                ModelState.AddModelError(string.Empty, "Sipariş detaylarından biri geçersiz.");
            }

            var selectedProductIds = validLines.Select(line => line.ProductID).Distinct().ToHashSet();
            var selectedProducts = products.Where(product => selectedProductIds.Contains(product.ProductID)).ToList();
            if (selectedProducts.Count != selectedProductIds.Count)
            {
                ModelState.AddModelError(string.Empty, "Seçilen ürünlerden biri bulunamadı.");
            }

            if (!ModelState.IsValid)
            {
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }

            var productById = selectedProducts.ToDictionary(product => product.ProductID);
            var subtotal = validLines.Sum(line => productById[line.ProductID].Price * line.Count);
            ResultDiscountDto? discount = null;
            if (!string.IsNullOrWhiteSpace(model.CouponCode))
            {
                var discountResponse = await client.GetAsync("https://localhost:7253/api/Discount");
                var discounts = JsonConvert.DeserializeObject<List<ResultDiscountDto>>(await discountResponse.Content.ReadAsStringAsync()) ?? new();
                discount = discounts.FirstOrDefault(x => x.Status && string.Equals(x.Code, model.CouponCode.Trim(), StringComparison.OrdinalIgnoreCase));
                if (discount == null) ModelState.AddModelError(string.Empty, "Geçersiz veya pasif kupon kodu.");
                else if ((discount.StartDate.HasValue && discount.StartDate > DateTime.Now) || (discount.EndDate.HasValue && discount.EndDate < DateTime.Now)) ModelState.AddModelError(string.Empty, "Kuponun geçerlilik tarihi uygun değil.");
                else if (discount.UsageLimit.HasValue && discount.UsedCount >= discount.UsageLimit) ModelState.AddModelError(string.Empty, "Kupon kullanım limitine ulaşmış.");
                else if (subtotal < (discount.MinimumCartAmount ?? 0)) ModelState.AddModelError(string.Empty, $"Bu kupon için minimum sepet tutarı {discount.MinimumCartAmount:N2} ₺ olmalıdır.");
            }
            if (!ModelState.IsValid)
            {
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }
            var eligible = discount == null ? 0 : validLines.Where(line => (!discount.ProductID.HasValue || line.ProductID == discount.ProductID) && (!discount.CategoryID.HasValue || productById[line.ProductID].CategoryID == discount.CategoryID)).Sum(line => productById[line.ProductID].Price * line.Count);
            if (discount != null && (discount.ProductID.HasValue || discount.CategoryID.HasValue) && eligible <= 0)
            {
                ModelState.AddModelError(string.Empty, "Kuponun geçerli olduğu ürün siparişte bulunmuyor.");
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }
            var discountAmount = discount == null ? 0 : (discount.DiscountType == "Fixed" ? Math.Min(discount.CouponAmount ?? 0, eligible == 0 ? subtotal : eligible) : (eligible == 0 ? subtotal : eligible) * (discount.CouponAmount ?? 0) / 100m);
            var discountedSubtotal = subtotal - discountAmount;
            model.Order.SubTotal = subtotal;
            model.Order.DiscountID = discount?.DiscountID;
            model.Order.DiscountCode = discount?.Code;
            model.Order.DiscountAmount = discountAmount;
            model.Order.VatRate = 10;
            model.Order.VatAmount = discountedSubtotal * .10m;
            model.Order.TotalPrice = discountedSubtotal + model.Order.VatAmount;
            if (string.Equals(action, "applyCoupon", StringComparison.OrdinalIgnoreCase))
            {
                ViewBag.CouponMessage = discount == null ? "Kupon uygulanmadı." : $"Kupon uygulandı: -{discountAmount:N2} ₺";
                model.Products = products;
                await LoadMenuTablesAsync(model.Order.MenuTableID);
                await LoadOrderStatusesAsync(model.Order.OrderStatusID);
                return View(model);
            }
            foreach (var removedDetail in existingDetails.Where(detail => !submittedIds.Contains(detail.OrderDetailID)))
            {
                var deleteResponse = await client.DeleteAsync($"{OrderDetailsApiUrl}/{removedDetail.OrderDetailID}");
                if (!deleteResponse.IsSuccessStatusCode)
                {
                    TempData["Error"] = "Siparişten ürün çıkarılamadı.";
                    return RedirectToAction(nameof(UpdateOrders), new { id = model.Order.OrderID });
                }
            }

            foreach (var line in validLines)
            {
                var product = productById[line.ProductID];
                var unitPrice = product.Price;
                if (line.OrderDetailID > 0)
                {
                    var detail = new
                    {
                        OrderDetailID = line.OrderDetailID,
                        ProductID = line.ProductID,
                        Count = line.Count,
                        UnitPrice = unitPrice,
                        TotalPrice = unitPrice * line.Count - (discount != null && eligible > 0 ? discountAmount * (unitPrice * line.Count) / eligible : 0),
                        GrossTotalPrice = unitPrice * line.Count,
                        DiscountAmount = discount != null && eligible > 0 ? discountAmount * (unitPrice * line.Count) / eligible : 0,
                        OrderID = model.Order.OrderID
                    };
                    using var detailContent = new StringContent(JsonConvert.SerializeObject(detail), Encoding.UTF8, "application/json");
                    var detailResponse = await client.PutAsync(OrderDetailsApiUrl, detailContent);
                    if (!detailResponse.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "Ürün detaylarından biri güncellenemedi.";
                        return RedirectToAction(nameof(UpdateOrders), new { id = model.Order.OrderID });
                    }
                }
                else
                {
                    var detail = new
                    {
                        ProductID = line.ProductID,
                        Count = line.Count,
                        UnitPrice = unitPrice,
                        TotalPrice = unitPrice * line.Count - (discount != null && eligible > 0 ? discountAmount * (unitPrice * line.Count) / eligible : 0),
                        GrossTotalPrice = unitPrice * line.Count,
                        DiscountAmount = discount != null && eligible > 0 ? discountAmount * (unitPrice * line.Count) / eligible : 0,
                        OrderID = model.Order.OrderID
                    };
                    using var detailContent = new StringContent(JsonConvert.SerializeObject(detail), Encoding.UTF8, "application/json");
                    var detailResponse = await client.PostAsync(OrderDetailsApiUrl, detailContent);
                    if (!detailResponse.IsSuccessStatusCode)
                    {
                        TempData["Error"] = "Yeni ürün siparişe eklenemedi.";
                        return RedirectToAction(nameof(UpdateOrders), new { id = model.Order.OrderID });
                    }
                }
            }

            var jsonData = JsonConvert.SerializeObject(model.Order);
            using var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
            var response = await client.PutAsync(ApiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Error = "Sipariş güncellenemedi.";
            if (response.Content != null)
            {
                var apiError = await response.Content.ReadAsStringAsync();
                if (!string.IsNullOrWhiteSpace(apiError))
                {
                    ViewBag.Error = apiError.Trim('"');
                }
            }
            model.Products = products;
            await LoadMenuTablesAsync(model.Order.MenuTableID);
            await LoadOrderStatusesAsync(model.Order.OrderStatusID);
            return View(model);
        }

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var orderResponse = await client.GetAsync($"{ApiUrl}/{id}");
            if (!orderResponse.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var orderJson = await orderResponse.Content.ReadAsStringAsync();
            var order = JsonConvert.DeserializeObject<ResultOrdersDto>(orderJson);
            if (order == null)
            {
                return NotFound();
            }

            var detailsResponse = await client.GetAsync($"https://localhost:7253/api/OrderDetail/ByOrder/{id}");
            if (!detailsResponse.IsSuccessStatusCode)
            {
                ViewBag.Error = "Sipariş detayları alınamadı.";
                return View(new OrderDetailsViewModel { Order = order });
            }

            var detailsJson = await detailsResponse.Content.ReadAsStringAsync();
            var details = JsonConvert.DeserializeObject<List<ResultOrderDetailsDto>>(detailsJson);
            return View(new OrderDetailsViewModel
            {
                Order = order,
                OrderDetails = details ?? new List<ResultOrderDetailsDto>()
            });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteOrders(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{ApiUrl}/{id}");

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            TempData["Error"] = "Sipariş silinemedi.";
            return RedirectToAction(nameof(Index));
        }

        private async Task LoadMenuTablesAsync(int? selectedTableID = null)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.GetAsync(MenuTablesApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                ViewBag.MenuTables = new List<SelectListItem>();
                if (ViewBag.Error == null)
                {
                    ViewBag.Error = "Masa listesi alınamadı.";
                }
                return;
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            var tables = JsonConvert.DeserializeObject<List<ResultMenuTableDto>>(jsonData) ?? new List<ResultMenuTableDto>();

            var orderedTables = !selectedTableID.HasValue
                ? tables.OrderBy(table => table.MenuTableID).ToList()
                : tables
                    .OrderByDescending(table => table.MenuTableID == selectedTableID.Value)
                    .ThenBy(table => table.MenuTableID)
                    .ToList();

            var menuItems = orderedTables
                .Select(table => new SelectListItem
                {
                    Value = table.MenuTableID.ToString(),
                    Text = table.Name,
                    Selected = table.MenuTableID == selectedTableID
                })
                .ToList();

            if (selectedTableID.HasValue && !menuItems.Any(item => item.Value == selectedTableID.Value.ToString()))
            {
                menuItems.Insert(0, new SelectListItem { Value = selectedTableID.Value.ToString(), Text = "Seçili masa", Selected = true });
            }

            ViewBag.MenuTables = menuItems;
        }

        private async Task LoadOrderStatusesAsync(int? selectedStatusID)
        {
            var statuses = await GetOrderStatusesAsync(_httpClientFactory.CreateClient());
            SetOrderStatuses(statuses, selectedStatusID);
        }

        private async Task<List<ResultOrderStatusDto>> GetOrderStatusesAsync(HttpClient client)
        {
            var response = await client.GetAsync(OrderStatusesApiUrl);
            if (!response.IsSuccessStatusCode)
            {
                return new List<ResultOrderStatusDto>();
            }

            var jsonData = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ResultOrderStatusDto>>(jsonData) ?? new List<ResultOrderStatusDto>();
        }

        private void SetOrderStatuses(List<ResultOrderStatusDto> statuses, int? selectedStatusID)
        {
            ViewBag.OrderStatuses = statuses
                .Select(status => new SelectListItem
                {
                    Value = status.OrderStatusID.ToString(),
                    Text = status.Name,
                    Selected = status.OrderStatusID == selectedStatusID
                })
                .ToList();
        }
    }
}
