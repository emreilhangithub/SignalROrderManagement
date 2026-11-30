using SignalRWebUI.Dtos.OrderDtos;
using SignalRWebUI.Dtos.OrderStatusDtos;

namespace SignalRWebUI.Models
{
    public class OrdersIndexViewModel
    {
        public List<ResultOrdersDto> Orders { get; set; } = new();
        public List<string> TableOptions { get; set; } = new();
        public List<ResultOrderStatusDto> StatusOptions { get; set; } = new();
        public string? Search { get; set; }
        public int? OrderStatusID { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public bool AllDates { get; set; }
        public string SortBy { get; set; } = "date-desc";
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int MatchingOrderCount { get; set; }
        public int OpenOrderCount { get; set; }
        public decimal MatchingTotalAmount { get; set; }
    }
}
