namespace Sample.GenAI.DataAccessLayer.Models
{
    public class Return
    {
        public string ReturnID { get; set; } = string.Empty;
        public string OrderID { get; set; } = string.Empty;
        public string ReturnDate { get; set; } = string.Empty;
        public string ReturnStatus { get; set; } = string.Empty;
        public string RefundAmount { get; set; } = string.Empty;
        public string RefundStatus { get; set; } = string.Empty;
    }
}
