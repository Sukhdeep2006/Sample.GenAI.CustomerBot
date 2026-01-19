# Sample.GenAI.DataAccessLayer

A data access layer for managing CSV-based data storage for orders, order details, returns, and inventory.

## Overview

This library provides a simple and efficient way to read, update, and add data to CSV files. It includes:

- **Model classes** for each entity (Order, OrderDetail, Return, Inventory)
- **Repository classes** with CRUD operations
- **Generic CSV helper** for file operations with thread-safety
- **Configuration management** for database path

## Configuration

### Database Folder Location

The library looks for the database folder in the following priority order:

1. **Project Database Folder (Primary)**: `{BaseDirectory}/Database`
   - This is the default and recommended location
   - The library will use this if the folder exists

2. **Config File Setting (Backup)**: Specified in `DAL-App.config`
   - Used only if the project database folder doesn't exist
   - Allows custom database locations for specific scenarios

### DAL-App.config Example

```xml
<configuration>
  <appSettings>
    <add key="DatabaseFolderPath" value="C:\Path\To\Your\Database" />
  </appSettings>
</configuration>
```

**Note**: In most cases, you don't need to configure this file. Simply ensure the `Database` folder exists in your application's base directory.

## Usage

### Basic Example

```csharp
using Sample.GenAI.DataAccessLayer;

// Create instance of the data access layer
var dal = new DataAccessLayer();

// Get all orders
var allOrders = dal.Orders.GetAll();

// Get a specific order
var order = dal.Orders.GetByOrderId("O1001");

// Add a new order
dal.Orders.Add(new Order
{
    OrderID = "O1021",
    CustomerName = "John Doe",
    OrderDate = "2025-12-19",
    Status = "Pending",
    ShippingDate = "",
    DeliveryDate = "",
    TotalAmount = "99.99"
});

// Update an order status
dal.Orders.UpdateStatus("O1001", "Delivered");

// Delete an order
dal.Orders.Delete("O1001");
```

### Order Operations

```csharp
var orderRepo = new OrderRepository();

// Get orders by status
var pendingOrders = orderRepo.GetByStatus("Pending");

// Get orders by customer name
var customerOrders = orderRepo.GetByCustomerName("Alice");

// Get orders in date range
var recentOrders = orderRepo.GetOrdersByDateRange("2025-12-01", "2025-12-15");

// Update entire order
orderRepo.Update("O1001", order => 
{
    order.Status = "Shipped";
    order.ShippingDate = "2025-12-20";
});
```

### Order Details Operations

```csharp
var detailRepo = new OrderDetailRepository();

// Get all details for an order
var orderDetails = detailRepo.GetByOrderId("O1001");

// Get all orders for a product
var productOrders = detailRepo.GetByProductSKU("P101");

// Add new order detail
detailRepo.Add(new OrderDetail
{
    DetailID = "D2024",
    OrderID = "O1021",
    ProductSKU = "P101",
    ProductName = "Wireless Ergonomic Mouse",
    Quantity = "2",
    UnitPrice = "25.50"
});

// Update quantity
detailRepo.UpdateQuantity("D2001", "3");

// Delete all details for an order
detailRepo.DeleteByOrderId("O1001");
```

### Return Operations

```csharp
var returnRepo = new ReturnRepository();

// Get returns by order
var orderReturns = returnRepo.GetByOrderId("O1004");

// Get returns by status
var receivedReturns = returnRepo.GetByReturnStatus("Received");
var pendingRefunds = returnRepo.GetByRefundStatus("Pending");

// Add new return
returnRepo.Add(new Return
{
    ReturnID = "R3008",
    OrderID = "O1021",
    ReturnDate = "2025-12-26",
    ReturnStatus = "Initiated",
    RefundAmount = "99.99",
    RefundStatus = "Pending"
});

// Update return status
returnRepo.UpdateReturnStatus("R3001", "Completed");

// Update refund status
returnRepo.UpdateRefundStatus("R3002", "Issued");
```

### Inventory Operations

```csharp
var inventoryRepo = new InventoryRepository();

// Get product by SKU
var product = inventoryRepo.GetByProductSKU("P101");

// Search by product name
var products = inventoryRepo.SearchByProductName("Mouse");

// Get products by category
var electronics = inventoryRepo.GetByCategory("Electronics");

// Get low stock items
var lowStock = inventoryRepo.GetLowStock(50);

// Add new product
inventoryRepo.Add(new Inventory
{
    ProductSKU = "P201",
    ProductName = "Wireless Keyboard",
    Category = "Electronics",
    StockQuantity = "100",
    Price = "79.99",
    LastRestocked = "2025-12-19"
});

// Update stock quantity
inventoryRepo.UpdateStock("P101", "200");

// Update price
inventoryRepo.UpdatePrice("P101", "29.99");

// Update multiple fields
inventoryRepo.Update("P101", product =>
{
    product.StockQuantity = "175";
    product.LastRestocked = "2025-12-19";
});
```

## Data Models

### Order
- OrderID
- CustomerName
- OrderDate
- Status
- ShippingDate
- DeliveryDate
- TotalAmount

### OrderDetail
- DetailID
- OrderID
- ProductSKU
- ProductName
- Quantity
- UnitPrice

### Return
- ReturnID
- OrderID
- ReturnDate
- ReturnStatus
- RefundAmount
- RefundStatus

### Inventory
- ProductSKU
- ProductName
- Category
- StockQuantity
- Price
- LastRestocked

## Thread Safety

All CSV operations are thread-safe, using lock mechanisms to prevent concurrent access issues.

## Error Handling

The library throws appropriate exceptions for:
- Missing configuration file
- Missing database folder path in configuration
- Non-existent database folder

Handle these exceptions in your application code as needed.
