# MCP Server - GenAI Customer Bot

A Model Context Protocol (MCP) server that exposes REST API endpoints as tools for AI agent workflows and Agentic AI applications.

## ?? Overview

This MCP server acts as a bridge between AI agents and your REST API, providing:
- **Tool Discovery**: AI agents can discover available tools and their capabilities
- **Tool Execution**: Execute tools with validated parameters
- **Category Organization**: Tools organized by domain (inventory, orders, etc.)
- **Health Monitoring**: Health check and statistics endpoints

## ?? Quick Start

### Prerequisites
- .NET 8 SDK
- Sample.GenAI.APIs project running on `http://localhost:5001`

### Running the MCP Server

1. **Start the backend API first:**
   ```bash
   cd Sample.GenAI.APIs
   dotnet run
   ```

2. **Then start the MCP Server:**
   ```bash
   cd Sample.GenAI.MCPServer
   dotnet run
   ```

3. **Access Swagger UI:**
   Navigate to `http://localhost:6001/swagger` (or the port shown in console)

## ?? API Endpoints

### Tool Discovery

#### List All Tools
```http
GET /mcp/tools
```
Returns all available tools with their definitions.

#### List Tools by Category
```http
GET /mcp/tools/category/{category}
```
Categories: `inventory`, `orders`, `orderdetails`, `returns`

#### Get Specific Tool
```http
GET /mcp/tools/{toolName}
```
Get detailed information about a specific tool.

### Tool Execution

#### Execute a Tool
```http
POST /mcp/execute
Content-Type: application/json

{
  "toolName": "get_order_by_id",
  "arguments": {
    "orderId": "ORD001"
  }
}
```

Response:
```json
{
  "success": true,
  "data": { /* tool result */ },
  "statusCode": 200,
  "toolName": "get_order_by_id",
  "errorMessage": null
}
```

### Server Information

#### Health Check
```http
GET /mcp/health
```
Returns server health status and availability.

#### Server Metadata
```http
GET /mcp/metadata
```
Returns server capabilities, version, and supported features.

#### Statistics
```http
GET /mcp/stats
```
Returns statistics about available tools and categories.

## ??? Available Tools (18 Total)

### Inventory Tools (7)
- `get_all_inventory` - Get all inventory items
- `get_inventory_by_sku` - Get product by SKU
- `get_inventory_by_category` - Filter by category
- `search_inventory_by_name` - Search by product name
- `get_low_stock_items` - Find low-stock items
- `update_inventory_stock` - Update stock quantity
- `update_inventory_price` - Update product price

### Order Tools (6)
- `get_all_orders` - Get all orders
- `get_order_by_id` - Get order by ID
- `get_orders_by_customer` - Filter by customer name
- `get_orders_by_status` - Filter by order status
- `get_orders_by_date_range` - Query by date range
- `update_order_status` - Update order status

### Order Details Tools (2)
- `get_order_details` - Get line items for an order
- `get_orders_by_product` - Find orders containing a product

### Returns Tools (7)
- `get_all_returns` - Get all returns
- `get_return_by_id` - Get return by ID
- `get_returns_by_order` - Get returns for an order
- `get_returns_by_status` - Filter by return status
- `get_returns_by_refund_status` - Filter by refund status
- `update_return_status` - Update return status
- `update_refund_status` - Update refund status

## ?? Usage Examples

### Example 1: Discover Available Tools
```bash
curl http://localhost:6001/mcp/tools
```

### Example 2: Get Tools for Inventory
```bash
curl http://localhost:6001/mcp/tools/category/inventory
```

### Example 3: Execute a Tool
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "get_order_by_id",
    "arguments": {
      "orderId": "ORD001"
    }
  }'
```

### Example 4: Find Low Stock Items
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "get_low_stock_items",
    "arguments": {
      "threshold": 10
    }
  }'
```

### Example 5: Update Order Status
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "update_order_status",
    "arguments": {
      "orderId": "ORD001",
      "newStatus": "Shipped"
    }
  }'
```

## ?? Integration with AI Agents

### Claude Desktop Integration

Add to your Claude Desktop config (`claude_desktop_config.json`):

```json
{
  "mcpServers": {
    "customer-bot": {
      "url": "http://localhost:6001/mcp",
      "capabilities": ["tool_discovery", "tool_execution"]
    }
  }
}
```

### LangChain Integration

```python
from langchain.tools import Tool
import requests

def execute_mcp_tool(tool_name: str, arguments: dict):
    response = requests.post(
        "http://localhost:6001/mcp/execute",
        json={
            "toolName": tool_name,
            "arguments": arguments
        }
    )
    return response.json()

# Create LangChain tool
order_lookup_tool = Tool(
    name="get_order_by_id",
    description="Retrieves order details by order ID",
    func=lambda order_id: execute_mcp_tool("get_order_by_id", {"orderId": order_id})
)
```

### Semantic Kernel Integration

```csharp
using Microsoft.SemanticKernel;

// Create MCP client
var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:6001") };

// Execute tool
var request = new {
    toolName = "get_order_by_id",
    arguments = new { orderId = "ORD001" }
};

var response = await httpClient.PostAsJsonAsync("/mcp/execute", request);
var result = await response.Content.ReadFromJsonAsync<ToolExecutionResponse>();
```

## ?? Configuration

### appsettings.json

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5001/api",
    "Timeout": 30
  }
}
```

Update `BaseUrl` if your backend API runs on a different port.

## ?? Tool Schema Example

Each tool includes a complete JSON schema:

```json
{
  "name": "get_order_by_id",
  "category": "orders",
  "description": "Retrieves a specific order by its unique order ID...",
  "method": "GET",
  "endpoint": "/orders/{orderId}",
  "inputSchema": {
    "type": "object",
    "properties": {
      "orderId": {
        "type": "string",
        "description": "The unique order identifier (e.g., ORD001)"
      }
    },
    "required": ["orderId"]
  }
}
```

## ?? Security Considerations

**Current Setup (Development):**
- CORS enabled for all origins
- No authentication required
- Suitable for local development and testing

**Production Recommendations:**
- Add API key authentication
- Restrict CORS to known AI agent origins
- Implement rate limiting
- Add request logging and monitoring
- Use HTTPS only
- Validate all input parameters

## ?? Monitoring & Logging

The server logs all tool executions:
```
[Information] Executing tool: get_order_by_id with arguments: {"orderId":"ORD001"}
[Information] Tool execution completed: get_order_by_id, StatusCode: 200
```

Check health and statistics:
```bash
# Health check
curl http://localhost:6001/mcp/health

# Statistics
curl http://localhost:6001/mcp/stats
```

## ?? Testing

### Using Swagger UI
1. Navigate to `/swagger`
2. Try the `/mcp/tools` endpoint to see available tools
3. Use `/mcp/execute` to test tool execution

### Using .http Files
Create `test-mcp.http`:
```http
@server = http://localhost:6001

### List all tools
GET {{server}}/mcp/tools

### Execute get order tool
POST {{server}}/mcp/execute
Content-Type: application/json

{
  "toolName": "get_order_by_id",
  "arguments": {
    "orderId": "ORD001"
  }
}
```

## ??? Architecture

```
AI Agent
   ?
MCP Server (Port 5000)
   ? HTTP Client
REST API (Port 5224)
   ?
DataAccessLayer
   ?
CSV Database
```

### Components

1. **MCPController**: Handles tool discovery and execution requests
2. **ToolRegistryService**: Maintains tool definitions and schemas
3. **ToolExecutionService**: Executes tools by calling backend API
4. **Models**: Tool definitions, requests, and responses

## ?? Adding New Tools

To add a new tool:

1. **Add to ToolRegistryService**:
```csharp
_tools["my_new_tool"] = new MCPTool
{
    Name = "my_new_tool",
    Category = "category",
    Description = "What the tool does",
    Method = "GET",
    Endpoint = "/api/endpoint",
    InputSchema = new ToolInputSchema
    {
        Properties = new Dictionary<string, ToolParameter>
        {
            ["param"] = new ToolParameter
            {
                Type = "string",
                Description = "Parameter description"
            }
        },
        Required = new List<string> { "param" }
    }
};
```

2. **No changes needed in execution service** - it automatically handles new tools!

3. **Test the new tool** using Swagger or `/mcp/execute`

## ?? Use Cases

### Customer Service Agent
```
Agent: "Check order ORD001 status"
MCP: Execute get_order_by_id(orderId="ORD001")
Agent: "Order is Shipped, sent on Jan 15"
```

### Inventory Management Agent
```
Agent: "What needs restocking?"
MCP: Execute get_low_stock_items(threshold=10)
Agent: "5 items below 10 units: [list]"
```

### Order Processing Agent
```
Agent: "Ship order ORD002"
MCP: Execute update_order_status(orderId="ORD002", newStatus="Shipped")
Agent: "Order ORD002 marked as Shipped"
```

## ?? Status Codes

| Code | Meaning |
|------|---------|
| 200 | Tool executed (check `success` field) |
| 400 | Invalid request |
| 404 | Tool not found |
| 500 | Server error |

## ?? Additional Resources

- **Backend API Docs**: `Sample.GenAI.APIs/README.md`
- **MCP Integration Guide**: `Sample.GenAI.APIs/MCP_INTEGRATION_GUIDE.md`
- **API Documentation**: `Sample.GenAI.APIs/API_DOCUMENTATION.md`
- **Swagger UI**: `/swagger`

## ?? Contributing

To extend the MCP server:
1. Add new tools in `ToolRegistryService`
2. Update this README
3. Test with AI agents
4. Document usage examples

## ?? Support

For questions or issues:
- Check Swagger UI for interactive documentation
- Review tool schemas at `/mcp/tools`
- Test tools at `/mcp/execute`
- Check health at `/mcp/health`
