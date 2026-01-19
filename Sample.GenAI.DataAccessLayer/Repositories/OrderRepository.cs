using Sample.GenAI.DataAccessLayer.Configuration;
using Sample.GenAI.DataAccessLayer.Helpers;
using Sample.GenAI.DataAccessLayer.Models;

namespace Sample.GenAI.DataAccessLayer.Repositories
{
    public class OrderRepository
    {
        private readonly CsvHelper<Order> _csvHelper;

        public OrderRepository()
        {
            var dbPath = ConfigurationHelper.GetDatabaseFolderPath();
            var filePath = Path.Combine(dbPath, "orders.csv");
            _csvHelper = new CsvHelper<Order>(filePath);
        }

        public List<Order> GetAll()
        {
            return _csvHelper.ReadAll();
        }

        public Order? GetByOrderId(string orderId)
        {
            return _csvHelper.FindFirst(o => o.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        }

        public List<Order> GetByCustomerName(string customerName)
        {
            return _csvHelper.FindAll(o => o.CustomerName.Contains(customerName, StringComparison.OrdinalIgnoreCase));
        }

        public List<Order> GetByStatus(string status)
        {
            return _csvHelper.FindAll(o => o.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Order order)
        {
            _csvHelper.Add(order);
        }

        public void Update(string orderId, Action<Order> updateAction)
        {
            _csvHelper.Update(o => o.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase), updateAction);
        }

        public void UpdateStatus(string orderId, string newStatus)
        {
            _csvHelper.Update(
                o => o.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase),
                o => o.Status = newStatus
            );
        }

        public void Delete(string orderId)
        {
            _csvHelper.Delete(o => o.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        }

        public List<Order> GetOrdersByDateRange(string startDate, string endDate)
        {
            return _csvHelper.FindAll(o =>
                string.Compare(o.OrderDate, startDate, StringComparison.Ordinal) >= 0 &&
                string.Compare(o.OrderDate, endDate, StringComparison.Ordinal) <= 0
            );
        }
    }
}
