using Sample.GenAI.MCPServer.Models;

namespace Sample.GenAI.MCPServer.Services;

/// <summary>
/// Registry service that defines and manages all available MCP tools.
/// This service maps REST API endpoints to MCP tool definitions for AI agents.
/// </summary>
public class ToolRegistryService
{
    private readonly Dictionary<string, MCPTool> _tools = new();

    public ToolRegistryService()
    {
        RegisterTools();
    }

    /// <summary>
    /// Gets all available tools.
    /// </summary>
    public IEnumerable<MCPTool> GetAllTools() => _tools.Values;

    /// <summary>
    /// Gets tools filtered by category.
    /// </summary>
    public IEnumerable<MCPTool> GetToolsByCategory(string category)
    {
        return _tools.Values.Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>
    /// Gets a specific tool by name.
    /// </summary>
    public MCPTool? GetTool(string toolName)
    {
        _tools.TryGetValue(toolName, out var tool);
        return tool;
    }

    private void RegisterTools()
    {
        // Inventory Tools
        RegisterInventoryTools();
        
        // Order Tools
        RegisterOrderTools();
        
        // Order Details Tools
        RegisterOrderDetailsTools();
        
        // Returns Tools
        RegisterReturnsTools();
    }

    private void RegisterInventoryTools()
    {
        _tools["get_all_inventory"] = new MCPTool
        {
            Name = "get_all_inventory",
            Category = "inventory",
            Description = "Retrieves all inventory items from the system with their current stock levels, prices, and categories. Use this to get a complete view of available products.",
            Method = "GET",
            Endpoint = "/api/inventory",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>(),
                Required = new List<string>()
            }
        };

        _tools["get_inventory_by_sku"] = new MCPTool
        {
            Name = "get_inventory_by_sku",
            Category = "inventory",
            Description = "Retrieves detailed information about a specific product using its SKU identifier. Returns product name, category, stock quantity, price, and last restock date.",
            Method = "GET",
            Endpoint = "/api/inventory/{productSKU}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["productSKU"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The unique product SKU identifier (e.g., PROD001)"
                    }
                },
                Required = new List<string> { "productSKU" }
            }
        };

        _tools["get_inventory_by_category"] = new MCPTool
        {
            Name = "get_inventory_by_category",
            Category = "inventory",
            Description = "Retrieves all inventory items belonging to a specific category (e.g., Electronics, Clothing, Furniture). Useful for browsing products by type.",
            Method = "GET",
            Endpoint = "/api/inventory/category/{category}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["category"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The product category name"
                    }
                },
                Required = new List<string> { "category" }
            }
        };

        _tools["search_inventory_by_name"] = new MCPTool
        {
            Name = "search_inventory_by_name",
            Category = "inventory",
            Description = "Searches for inventory items by product name using case-insensitive partial matching. Useful when you know part of a product name but not the exact SKU.",
            Method = "GET",
            Endpoint = "/api/inventory/search/{productName}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["productName"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The product name or partial name to search for"
                    }
                },
                Required = new List<string> { "productName" }
            }
        };

        _tools["get_low_stock_items"] = new MCPTool
        {
            Name = "get_low_stock_items",
            Category = "inventory",
            Description = "Retrieves all inventory items with stock quantity at or below the specified threshold. Essential for identifying products that need restocking to prevent stockouts.",
            Method = "GET",
            Endpoint = "/api/inventory/low-stock/{threshold}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["threshold"] = new ToolParameter
                    {
                        Type = "integer",
                        Description = "The stock quantity threshold (e.g., 10 for items with 10 or fewer units)",
                        Default = 10
                    }
                },
                Required = new List<string> { "threshold" }
            }
        };

        _tools["update_inventory_stock"] = new MCPTool
        {
            Name = "update_inventory_stock",
            Category = "inventory",
            Description = "Updates only the stock quantity for a specific inventory item. Use this for quick stock adjustments after receiving shipments or making inventory corrections.",
            Method = "PATCH",
            Endpoint = "/api/inventory/{productSKU}/stock",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["productSKU"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The product SKU of the item to update"
                    },
                    ["newStockQuantity"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The new stock quantity value"
                    }
                },
                Required = new List<string> { "productSKU", "newStockQuantity" }
            }
        };

        _tools["update_inventory_price"] = new MCPTool
        {
            Name = "update_inventory_price",
            Category = "inventory",
            Description = "Updates only the price for a specific inventory item. Use this for price adjustments, promotions, or market-based pricing updates.",
            Method = "PATCH",
            Endpoint = "/api/inventory/{productSKU}/price",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["productSKU"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The product SKU of the item to update"
                    },
                    ["newPrice"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The new price value"
                    }
                },
                Required = new List<string> { "productSKU", "newPrice" }
            }
        };
    }

    private void RegisterOrderTools()
    {
        _tools["get_all_orders"] = new MCPTool
        {
            Name = "get_all_orders",
            Category = "orders",
            Description = "Retrieves all orders in the system with customer details, dates, and statuses. Use this for general order management and overview.",
            Method = "GET",
            Endpoint = "/api/orders",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>(),
                Required = new List<string>()
            }
        };

        _tools["get_order_by_id"] = new MCPTool
        {
            Name = "get_order_by_id",
            Category = "orders",
            Description = "Retrieves a specific order by its unique order ID. Returns complete order details including customer name, dates, status, and total amount. Perfect for customer service inquiries.",
            Method = "GET",
            Endpoint = "/api/orders/{orderId}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["orderId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The unique order identifier (e.g., ORD001)"
                    }
                },
                Required = new List<string> { "orderId" }
            }
        };

        _tools["get_orders_by_customer"] = new MCPTool
        {
            Name = "get_orders_by_customer",
            Category = "orders",
            Description = "Retrieves all orders for a specific customer using case-insensitive partial name matching. Perfect for customer service scenarios to view order history.",
            Method = "GET",
            Endpoint = "/api/orders/customer/{customerName}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["customerName"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The customer name or partial name to search for"
                    }
                },
                Required = new List<string> { "customerName" }
            }
        };

        _tools["get_orders_by_status"] = new MCPTool
        {
            Name = "get_orders_by_status",
            Category = "orders",
            Description = "Retrieves all orders with a specific status. Common statuses: Pending, Processing, Shipped, Delivered, Cancelled. Useful for workflow management and order tracking.",
            Method = "GET",
            Endpoint = "/api/orders/status/{status}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["status"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The order status to filter by",
                        Enum = new List<string> { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" }
                    }
                },
                Required = new List<string> { "status" }
            }
        };

        _tools["get_orders_by_date_range"] = new MCPTool
        {
            Name = "get_orders_by_date_range",
            Category = "orders",
            Description = "Retrieves orders placed within a specific date range. Useful for reporting, analytics, and finding orders from a particular time period.",
            Method = "GET",
            Endpoint = "/api/orders/date-range",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["startDate"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The start date in YYYY-MM-DD format (e.g., 2024-01-01)"
                    },
                    ["endDate"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The end date in YYYY-MM-DD format (e.g., 2024-12-31)"
                    }
                },
                Required = new List<string> { "startDate", "endDate" }
            }
        };

        _tools["update_order_status"] = new MCPTool
        {
            Name = "update_order_status",
            Category = "orders",
            Description = "Updates only the status of an existing order. Use this for order lifecycle management as orders move through processing, shipping, and delivery stages.",
            Method = "PATCH",
            Endpoint = "/api/orders/{orderId}/status",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["orderId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The order ID of the order to update"
                    },
                    ["newStatus"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The new status value",
                        Enum = new List<string> { "Pending", "Processing", "Shipped", "Delivered", "Cancelled" }
                    }
                },
                Required = new List<string> { "orderId", "newStatus" }
            }
        };
    }

    private void RegisterOrderDetailsTools()
    {
        _tools["get_order_details"] = new MCPTool
        {
            Name = "get_order_details",
            Category = "orderdetails",
            Description = "Retrieves all line items for a specific order. Use this to see what products were included in an order, their quantities, and unit prices. Essential for order verification and customer inquiries.",
            Method = "GET",
            Endpoint = "/api/orderdetails/order/{orderId}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["orderId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The order ID to retrieve details for"
                    }
                },
                Required = new List<string> { "orderId" }
            }
        };

        _tools["get_orders_by_product"] = new MCPTool
        {
            Name = "get_orders_by_product",
            Category = "orderdetails",
            Description = "Retrieves all order details that include a specific product. Useful for tracking which orders contain a particular product, analyzing product sales, or investigating product-specific issues.",
            Method = "GET",
            Endpoint = "/api/orderdetails/product/{productSKU}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["productSKU"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The product SKU to search for"
                    }
                },
                Required = new List<string> { "productSKU" }
            }
        };
    }

    private void RegisterReturnsTools()
    {
        _tools["get_all_returns"] = new MCPTool
        {
            Name = "get_all_returns",
            Category = "returns",
            Description = "Retrieves all returns in the system with status, refund information, and associated order IDs. Use this for returns management overview.",
            Method = "GET",
            Endpoint = "/api/returns",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>(),
                Required = new List<string>()
            }
        };

        _tools["get_return_by_id"] = new MCPTool
        {
            Name = "get_return_by_id",
            Category = "returns",
            Description = "Retrieves detailed information about a specific return using its return ID. Returns include order ID, dates, return status, refund amount, and refund status.",
            Method = "GET",
            Endpoint = "/api/returns/{returnId}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["returnId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The unique return identifier (e.g., RET001)"
                    }
                },
                Required = new List<string> { "returnId" }
            }
        };

        _tools["get_returns_by_order"] = new MCPTool
        {
            Name = "get_returns_by_order",
            Category = "returns",
            Description = "Retrieves all returns associated with a specific order. An order can have multiple returns if different products were returned separately. Important for tracking return history and patterns.",
            Method = "GET",
            Endpoint = "/api/returns/order/{orderId}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["orderId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The order ID to retrieve returns for"
                    }
                },
                Required = new List<string> { "orderId" }
            }
        };

        _tools["get_returns_by_status"] = new MCPTool
        {
            Name = "get_returns_by_status",
            Category = "returns",
            Description = "Retrieves all returns with a specific return status. Common statuses: Pending, Approved, Rejected, Received, Completed. Essential for return workflow management.",
            Method = "GET",
            Endpoint = "/api/returns/return-status/{returnStatus}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["returnStatus"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The return status to filter by",
                        Enum = new List<string> { "Pending", "Approved", "Rejected", "Received", "Completed" }
                    }
                },
                Required = new List<string> { "returnStatus" }
            }
        };

        _tools["get_returns_by_refund_status"] = new MCPTool
        {
            Name = "get_returns_by_refund_status",
            Category = "returns",
            Description = "Retrieves all returns with a specific refund status. Common statuses: Pending, Processing, Completed, Failed. Helps track refund processing workflow.",
            Method = "GET",
            Endpoint = "/api/returns/refund-status/{refundStatus}",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["refundStatus"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The refund status to filter by",
                        Enum = new List<string> { "Pending", "Processing", "Completed", "Failed" }
                    }
                },
                Required = new List<string> { "refundStatus" }
            }
        };

        _tools["update_return_status"] = new MCPTool
        {
            Name = "update_return_status",
            Category = "returns",
            Description = "Updates only the return status for a specific return. Use this to track the return lifecycle as it moves from Pending to Approved to Received and finally Completed.",
            Method = "PATCH",
            Endpoint = "/api/returns/{returnId}/return-status",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["returnId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The return ID of the return to update"
                    },
                    ["newStatus"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The new return status value",
                        Enum = new List<string> { "Pending", "Approved", "Rejected", "Received", "Completed" }
                    }
                },
                Required = new List<string> { "returnId", "newStatus" }
            }
        };

        _tools["update_refund_status"] = new MCPTool
        {
            Name = "update_refund_status",
            Category = "returns",
            Description = "Updates only the refund status for a specific return. Use this to track refund processing as it moves from Pending to Processing to Completed. Independent from return status for better workflow control.",
            Method = "PATCH",
            Endpoint = "/api/returns/{returnId}/refund-status",
            InputSchema = new ToolInputSchema
            {
                Type = "object",
                Properties = new Dictionary<string, ToolParameter>
                {
                    ["returnId"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The return ID of the return to update"
                    },
                    ["newStatus"] = new ToolParameter
                    {
                        Type = "string",
                        Description = "The new refund status value",
                        Enum = new List<string> { "Pending", "Processing", "Completed", "Failed" }
                    }
                },
                Required = new List<string> { "returnId", "newStatus" }
            }
        };
    }
}
