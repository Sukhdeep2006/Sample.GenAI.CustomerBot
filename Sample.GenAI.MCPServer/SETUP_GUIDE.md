# MCP Server Setup Guide for Agentic AI Workflows

## ?? Overview

This guide walks you through setting up the complete MCP (Model Context Protocol) server for Agentic AI workflows.

## ?? Prerequisites

- ? .NET 8 SDK installed
- ? Visual Studio 2022 or VS Code
- ? Sample.GenAI.APIs project configured
- ? Sample.GenAI.DataAccessLayer with CSV data

## ?? Step-by-Step Setup

### Step 1: Verify Project Structure

Ensure you have the following projects:
```
Sample.GenAI.CustomerBot/
??? Sample.GenAI.DataAccessLayer/    # CSV data access
??? Sample.GenAI.APIs/               # REST API (Port 5224)
??? Sample.GenAI.MCPServer/          # MCP Server (Port 5000)
```

### Step 2: Ensure Database is Set Up

1. **Verify Database folder exists:**
   ```
   Sample.GenAI.DataAccessLayer/Database/
   ??? inventory.csv
   ??? orders.csv
   ??? orderDetails.csv
   ??? returns.csv
   ```

2. **The DataAccessLayer will automatically use the project Database folder first**

### Step 3: Start the Backend REST API

1. **Open terminal in the APIs project:**
   ```bash
   cd Sample.GenAI.APIs
   ```

2. **Run the API:**
   ```bash
   dotnet run
   ```

3. **Verify it's running:**
   - Look for: `Now listening on: http://localhost:5001`
   - Open browser: `http://localhost:5001/swagger`

4. **Test a quick endpoint:**
   ```bash
   curl http://localhost:5001/api/inventory
   ```

### Step 4: Start the MCP Server

1. **Open a NEW terminal in the MCP Server project:**
   ```bash
   cd Sample.GenAI.MCPServer
   ```

2. **Run the MCP Server:**
   ```bash
   dotnet run
   ```

3. **Verify it's running:**
   - Look for startup logs:
     ```
     MCP Server starting...
     Swagger UI available at: /swagger
     Tool discovery endpoint: /mcp/tools
     Tool execution endpoint: /mcp/execute
     Now listening on: http://localhost:6001
     ```

4. **Open Swagger UI:**
   - Navigate to: `http://localhost:6001/swagger`

### Step 5: Verify MCP Server is Working

1. **Check health:**
   ```bash
   curl http://localhost:6001/mcp/health
   ```
   
   Expected response:
   ```json
   {
     "status": "healthy",
     "server": "MCP Server",
     "version": "1.0.0",
     "timestamp": "2024-01-20T...",
     "toolsAvailable": 18
   }
   ```

2. **List all tools:**
   ```bash
   curl http://localhost:6001/mcp/tools
   ```

3. **Test tool execution:**
   ```bash
   curl -X POST http://localhost:6001/mcp/execute \
     -H "Content-Type: application/json" \
     -d '{
       "toolName": "get_all_inventory",
       "arguments": {}
     }'
   ```

## ?? Testing the Complete System

### Test 1: Inventory Query
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "get_low_stock_items",
    "arguments": {
      "threshold": 50
    }
  }'
```

### Test 2: Order Lookup
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "get_order_by_id",
    "arguments": {
      "orderId": "O1001"
    }
  }'
```

### Test 3: Update Operation
```bash
curl -X POST http://localhost:6001/mcp/execute \
  -H "Content-Type: application/json" \
  -d '{
    "toolName": "update_order_status",
    "arguments": {
      "orderId": "O1001",
      "newStatus": "Shipped"
    }
  }'
```

## ?? Integrating with AI Agents

### Option 1: Direct HTTP Integration

Your AI agent can make HTTP POST requests to `/mcp/execute`:

```python
import requests

def call_mcp_tool(tool_name, arguments):
    response = requests.post(
        "http://localhost:6001/mcp/execute",
        json={
            "toolName": tool_name,
            "arguments": arguments
        }
    )
    result = response.json()
    
    if result["success"]:
        return result["data"]
    else:
        raise Exception(result["errorMessage"])

# Example usage
order = call_mcp_tool("get_order_by_id", {"orderId": "O1001"})
print(f"Order status: {order['status']}")
```

### Option 2: LangChain Integration

```python
from langchain.tools import Tool
from langchain.agents import AgentExecutor, create_openai_functions_agent
from langchain_openai import ChatOpenAI
import requests

def execute_mcp_tool(tool_input: str) -> str:
    """Execute an MCP tool with JSON input"""
    import json
    params = json.loads(tool_input)
    
    response = requests.post(
        "http://localhost:6001/mcp/execute",
        json={
            "toolName": params["tool"],
            "arguments": params.get("args", {})
        }
    )
    
    result = response.json()
    if result["success"]:
        return json.dumps(result["data"])
    return f"Error: {result['errorMessage']}"

# Create tools
inventory_tool = Tool(
    name="check_inventory",
    description="Check inventory status. Input should be JSON with 'tool' and 'args' keys",
    func=execute_mcp_tool
)

order_tool = Tool(
    name="manage_orders",
    description="Manage customer orders. Input should be JSON with 'tool' and 'args' keys",
    func=execute_mcp_tool
)

# Create agent
llm = ChatOpenAI(temperature=0)
tools = [inventory_tool, order_tool]
agent = create_openai_functions_agent(llm, tools, prompt)
agent_executor = AgentExecutor(agent=agent, tools=tools)
```

### Option 3: Semantic Kernel Integration

```csharp
using Microsoft.SemanticKernel;
using System.Net.Http.Json;

public class MCPPlugin
{
    private readonly HttpClient _httpClient;

    public MCPPlugin()
    {
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:6001")
        };
    }

    [SKFunction, Description("Get order information by order ID")]
    public async Task<string> GetOrder(
        [Description("The order ID to look up")] string orderId)
    {
        var request = new
        {
            toolName = "get_order_by_id",
            arguments = new { orderId }
        };

        var response = await _httpClient.PostAsJsonAsync("/mcp/execute", request);
        var result = await response.Content.ReadFromJsonAsync<ToolExecutionResponse>();

        return result?.Success == true
            ? JsonSerializer.Serialize(result.Data)
            : result?.ErrorMessage ?? "Unknown error";
    }

    [SKFunction, Description("Check low stock items")]
    public async Task<string> CheckLowStock(
        [Description("Stock threshold")] int threshold = 10)
    {
        var request = new
        {
            toolName = "get_low_stock_items",
            arguments = new { threshold }
        };

        var response = await _httpClient.PostAsJsonAsync("/mcp/execute", request);
        var result = await response.Content.ReadFromJsonAsync<ToolExecutionResponse>();

        return result?.Success == true
            ? JsonSerializer.Serialize(result.Data)
            : result?.ErrorMessage ?? "Unknown error";
    }
}

// Register with kernel
var kernel = Kernel.CreateBuilder()
    .AddOpenAIChatCompletion("gpt-4", apiKey)
    .Build();

kernel.ImportPluginFromObject(new MCPPlugin(), "CustomerBot");
```

### Option 4: Custom AI Agent

```csharp
using System.Text.Json;

public class CustomerServiceAgent
{
    private readonly HttpClient _mcpClient;

    public CustomerServiceAgent()
    {
        _mcpClient = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:6001")
        };
    }

    public async Task<string> ProcessUserQuery(string query)
    {
        // Parse user intent
        var (toolName, arguments) = ParseQuery(query);

        // Execute tool via MCP
        var request = new
        {
            toolName,
            arguments
        };

        var response = await _mcpClient.PostAsJsonAsync("/mcp/execute", request);
        var result = await response.Content.ReadFromJsonAsync<ToolExecutionResponse>();

        // Format response for user
        return FormatResponse(result);
    }

    private (string toolName, Dictionary<string, object> arguments) ParseQuery(string query)
    {
        // Your query parsing logic
        // Map natural language to tool calls
        if (query.Contains("order") && query.Contains("status"))
        {
            var orderId = ExtractOrderId(query);
            return ("get_order_by_id", new Dictionary<string, object>
            {
                ["orderId"] = orderId
            });
        }

        // Add more patterns...
        throw new NotSupportedException($"Cannot parse query: {query}");
    }
}
```

## ?? Available Tools Summary

| Category | Tools | Purpose |
|----------|-------|---------|
| **Inventory** | 7 tools | Stock management, price updates |
| **Orders** | 6 tools | Order tracking, status updates |
| **Order Details** | 2 tools | Line item management |
| **Returns** | 7 tools | Return processing, refunds |

Total: **18 tools** ready for AI agents

## ?? Troubleshooting

### Issue: MCP Server can't connect to API

**Solution:**
1. Verify API is running: `curl http://localhost:5001/api/inventory`
2. Check `appsettings.json` in MCP Server:
   ```json
   "ApiSettings": {
     "BaseUrl": "http://localhost:5001/api"
   }
   ```

### Issue: Tool execution returns 404

**Solution:**
1. Check tool name is correct: `curl http://localhost:6001/mcp/tools`
2. Verify tool exists in the list
3. Check capitalization (tool names are case-sensitive)

### Issue: Database folder not found

**Solution:**
1. Verify `Sample.GenAI.DataAccessLayer/Database/` exists
2. Ensure CSV files are present
3. Check DataAccessLayer project builds successfully

### Issue: CORS errors from browser

**Solution:**
- MCP Server has CORS enabled for all origins
- For production, configure specific origins in `Program.cs`

## ?? Monitoring Your System

### View Logs
Both servers log important information:

**API Server logs:**
```
[Information] HTTP GET /api/inventory responded 200
```

**MCP Server logs:**
```
[Information] Executing tool: get_all_inventory
[Information] Tool execution completed: get_all_inventory, StatusCode: 200
```

### Health Checks

**API Health:**
```bash
curl http://localhost:5001/api/inventory
```

**MCP Health:**
```bash
curl http://localhost:6001/mcp/health
```

**MCP Statistics:**
```bash
curl http://localhost:6001/mcp/stats
```

## ?? Next Steps

1. **Test all tools** using the `.http` file
2. **Integrate with your AI framework** (LangChain, Semantic Kernel, etc.)
3. **Build your AI agent** using the MCP tools
4. **Add authentication** for production use
5. **Implement logging and monitoring**
6. **Scale horizontally** as needed

## ?? Additional Resources

- **MCP Server README**: `Sample.GenAI.MCPServer/README.md`
- **API Documentation**: `Sample.GenAI.APIs/README.md`
- **Test Requests**: Use `.http` files in both projects
- **Swagger UIs**:
  - API: `http://localhost:5001/swagger`
  - MCP: `http://localhost:6001/swagger`

## ? Checklist

- [ ] .NET 8 SDK installed
- [ ] Database CSV files present
- [ ] API project running on port 5224
- [ ] MCP Server running on port 5000
- [ ] Health check passes
- [ ] Can list tools via `/mcp/tools`
- [ ] Can execute a test tool
- [ ] Swagger UI accessible
- [ ] Ready to integrate with AI agent

## ?? You're Ready!

Your MCP Server is now ready for Agentic AI workflows! Start building your AI agents and let them interact with your customer bot system through the MCP protocol.

**Happy AI Building! ??**
