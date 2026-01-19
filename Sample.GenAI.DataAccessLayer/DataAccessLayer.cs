using Sample.GenAI.DataAccessLayer.Repositories;

namespace Sample.GenAI.DataAccessLayer
{
    /// <summary>
    /// Main data access layer class providing access to all repositories.
    /// </summary>
    public class DataAccessLayer
    {
        private OrderRepository? _orderRepository;
        private OrderDetailRepository? _orderDetailRepository;
        private ReturnRepository? _returnRepository;
        private InventoryRepository? _inventoryRepository;

        public OrderRepository Orders => _orderRepository ??= new OrderRepository();
        public OrderDetailRepository OrderDetails => _orderDetailRepository ??= new OrderDetailRepository();
        public ReturnRepository Returns => _returnRepository ??= new ReturnRepository();
        public InventoryRepository Inventory => _inventoryRepository ??= new InventoryRepository();
    }
}
