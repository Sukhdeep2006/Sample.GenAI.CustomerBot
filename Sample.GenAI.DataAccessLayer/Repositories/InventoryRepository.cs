using Sample.GenAI.DataAccessLayer.Configuration;
using Sample.GenAI.DataAccessLayer.Helpers;
using Sample.GenAI.DataAccessLayer.Models;

namespace Sample.GenAI.DataAccessLayer.Repositories
{
    public class InventoryRepository
    {
        private readonly CsvHelper<Inventory> _csvHelper;

        public InventoryRepository()
        {
            var dbPath = ConfigurationHelper.GetDatabaseFolderPath();
            var filePath = Path.Combine(dbPath, "inventory.csv");
            _csvHelper = new CsvHelper<Inventory>(filePath);
        }

        public List<Inventory> GetAll()
        {
            return _csvHelper.ReadAll();
        }

        public Inventory? GetByProductSKU(string productSKU)
        {
            return _csvHelper.FindFirst(i => i.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase));
        }

        public List<Inventory> GetByCategory(string category)
        {
            return _csvHelper.FindAll(i => i.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
        }

        public List<Inventory> SearchByProductName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
            {
                return new List<Inventory>();
            }

            var searchWords = productName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            
            return _csvHelper.FindAll(i =>
            {
                var itemName = i.ProductName;
                return searchWords.All(word => itemName.Contains(word, StringComparison.OrdinalIgnoreCase));
            });
        }

        public List<Inventory> GetLowStock(int threshold)
        {
            return _csvHelper.FindAll(i =>
            {
                if (int.TryParse(i.StockLevel, out int stock))
                {
                    return stock <= threshold;
                }
                return false;
            });
        }

        public void Add(Inventory inventory)
        {
            _csvHelper.Add(inventory);
        }

        public void Update(string productSKU, Action<Inventory> updateAction)
        {
            _csvHelper.Update(i => i.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase), updateAction);
        }

        public void UpdateStock(string productSKU, string newStockQuantity)
        {
            _csvHelper.Update(
                i => i.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase),
                i => i.StockLevel = newStockQuantity
            );
        }

        public void UpdatePrice(string productSKU, string newPrice)
        {
            _csvHelper.Update(
                i => i.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase),
                i => i.UnitPrice = newPrice
            );
        }

        public void Delete(string productSKU)
        {
            _csvHelper.Delete(i => i.ProductSKU.Equals(productSKU, StringComparison.OrdinalIgnoreCase));
        }
    }
}
