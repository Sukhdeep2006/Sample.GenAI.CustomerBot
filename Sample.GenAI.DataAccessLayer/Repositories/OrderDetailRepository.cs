using Sample.GenAI.DataAccessLayer.Configuration;
using Sample.GenAI.DataAccessLayer.Helpers;
using Sample.GenAI.DataAccessLayer.Models;

namespace Sample.GenAI.DataAccessLayer.Repositories
{
    public class OrderDetailRepository
    {
        private readonly CsvHelper<OrderDetail> _csvHelper;

        public OrderDetailRepository()
        {
            var dbPath = ConfigurationHelper.GetDatabaseFolderPath();
            var filePath = Path.Combine(dbPath, "orderDetails.csv");
            _csvHelper = new CsvHelper<OrderDetail>(filePath);
        }

        public List<OrderDetail> GetAll()
        {
            return _csvHelper.ReadAll();
        }

        public OrderDetail? GetByDetailId(string detailId)
        {
            return _csvHelper.FindFirst(d => d.DetailID.Equals(detailId, StringComparison.OrdinalIgnoreCase));
        }

        public List<OrderDetail> GetByOrderId(string orderId)
        {
            return _csvHelper.FindAll(d => d.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        }

        public List<OrderDetail> GetByProductSKU(string productSKU)
        {
            return _csvHelper.FindAll(d => d.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(OrderDetail orderDetail)
        {
            _csvHelper.Add(orderDetail);
        }

        public void Update(string detailId, Action<OrderDetail> updateAction)
        {
            _csvHelper.Update(d => d.DetailID.Equals(detailId, StringComparison.OrdinalIgnoreCase), updateAction);
        }

        public void UpdateQuantity(string detailId, string newQuantity)
        {
            _csvHelper.Update(
                d => d.DetailID.Equals(detailId, StringComparison.OrdinalIgnoreCase),
                d => d.Quantity = newQuantity
            );
        }

        public void Delete(string detailId)
        {
            _csvHelper.Delete(d => d.DetailID.Equals(detailId, StringComparison.OrdinalIgnoreCase));
        }

        public void DeleteByOrderId(string orderId)
        {
            _csvHelper.Delete(d => d.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
