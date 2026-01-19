namespace Sample.GenAI.DataAccessLayer.Models
{
    public class Order
    {
        public string OrderID { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string OrderDate { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string ShippingDate { get; set; } = string.Empty;
        public string DeliveryDate { get; set; } = string.Empty;
        public string TotalAmount { get; set; } = string.Empty;
    }
}
