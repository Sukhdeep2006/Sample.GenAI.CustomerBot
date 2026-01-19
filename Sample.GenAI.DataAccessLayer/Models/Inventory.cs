namespace Sample.GenAI.DataAccessLayer.Models
{
    public class Inventory
    {
        public string ProductSKU { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string StockLevel { get; set; } = string.Empty;
        public string UnitPrice { get; set; } = string.Empty;
        public string LastRestocked { get; set; } = string.Empty;
    }
}
