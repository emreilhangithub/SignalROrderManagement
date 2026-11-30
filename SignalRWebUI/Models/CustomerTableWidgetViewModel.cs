namespace SignalRWebUI.Models
{
    public class CustomerTableWidgetViewModel
    {
        public int? MenuTableID { get; set; }
        public string? TableName { get; set; }

        public bool HasSelectedTable => MenuTableID.HasValue && !string.IsNullOrWhiteSpace(TableName);
    }
}
