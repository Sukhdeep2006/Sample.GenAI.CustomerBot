namespace Sample.GenAI.DataAccessLayer.Models
{
    public class OrderDetail
    {
        public string DetailID { get; set; } = string.Empty;
        public string OrderID { get; set; } = string.Empty;
        public string ProductSKU { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public string Quantity { get; set; } = string.Empty;
        public string UnitPrice { get; set; } = string.Empty;
    }
}
