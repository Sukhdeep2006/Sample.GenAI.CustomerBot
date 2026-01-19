using Sample.GenAI.DataAccessLayer.Configuration;
using Sample.GenAI.DataAccessLayer.Helpers;
using Sample.GenAI.DataAccessLayer.Models;

namespace Sample.GenAI.DataAccessLayer.Repositories
{
    public class ReturnRepository
    {
        private readonly CsvHelper<Return> _csvHelper;

        public ReturnRepository()
        {
            var dbPath = ConfigurationHelper.GetDatabaseFolderPath();
            var filePath = Path.Combine(dbPath, "returns.csv");
            _csvHelper = new CsvHelper<Return>(filePath);
        }

        public List<Return> GetAll()
        {
            return _csvHelper.ReadAll();
        }

        public Return? GetByReturnId(string returnId)
        {
            return _csvHelper.FindFirst(r => r.ReturnID.Equals(returnId, StringComparison.OrdinalIgnoreCase));
        }

        public List<Return> GetByOrderId(string orderId)
        {
            return _csvHelper.FindAll(r => r.OrderID.Equals(orderId, StringComparison.OrdinalIgnoreCase));
        }

        public List<Return> GetByReturnStatus(string returnStatus)
        {
            return _csvHelper.FindAll(r => r.ReturnStatus.Equals(returnStatus, StringComparison.OrdinalIgnoreCase));
        }

        public List<Return> GetByRefundStatus(string refundStatus)
        {
            return _csvHelper.FindAll(r => r.RefundStatus.Equals(refundStatus, StringComparison.OrdinalIgnoreCase));
        }

        public void Add(Return returnRecord)
        {
            _csvHelper.Add(returnRecord);
        }

        public void Update(string returnId, Action<Return> updateAction)
        {
            _csvHelper.Update(r => r.ReturnID.Equals(returnId, StringComparison.OrdinalIgnoreCase), updateAction);
        }

        public void UpdateReturnStatus(string returnId, string newStatus)
        {
            _csvHelper.Update(
                r => r.ReturnID.Equals(returnId, StringComparison.OrdinalIgnoreCase),
                r => r.ReturnStatus = newStatus
            );
        }

        public void UpdateRefundStatus(string returnId, string newStatus)
        {
            _csvHelper.Update(
                r => r.ReturnID.Equals(returnId, StringComparison.OrdinalIgnoreCase),
                r => r.RefundStatus = newStatus
            );
        }

        public void Delete(string returnId)
        {
            _csvHelper.Delete(r => r.ReturnID.Equals(returnId, StringComparison.OrdinalIgnoreCase));
        }
    }
}
