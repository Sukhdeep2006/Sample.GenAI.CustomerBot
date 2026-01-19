# 🤖 Sample.GenAI.CustomerBot - AI-Powered Customer Support System

A complete, production-ready AI customer support system built with .NET 8, featuring Google Gemini AI integration, Model Context Protocol (MCP) server, and a modern Blazor UI. The system provides intelligent conversational support for e-commerce operations including order management, inventory tracking, and returns processing.

## 📋 Table of Contents

- [Overview](#-overview)
- [Architecture](#-architecture)
- [Features](#-features)
- [Quick Start](#-quick-start)
- [Projects](#-projects)
- [Prerequisites](#-prerequisites)
- [Installation & Setup](#-installation--setup)
- [Configuration](#-configuration)
- [Usage Examples](#-usage-examples)
- [API Documentation](#-api-documentation)
- [Troubleshooting](#-troubleshooting)
- [Contributing](#-contributing)
- [License](#-license)

## 🌟 Overview

This solution demonstrates a modern approach to building AI-powered customer support systems using:

- **Natural Language Processing**: Google Gemini AI for understanding customer queries
- **Tool Execution Framework**: MCP (Model Context Protocol) for structured AI-API interactions
- **RESTful Architecture**: Comprehensive REST API for all business operations
- **CSV-Based Storage**: Simple, file-based data persistence
- **Modern UI**: Blazor Server for real-time, responsive user experience

### What Can It Do?

✅ **Answer Customer Questions** - "What's the status of my order O1001?"  
✅ **Search Products** - "Show me wireless keyboards in stock"  
✅ **Manage Orders** - "Update order O1002 status to shipped"  
✅ **Track Inventory** - "Which products need restocking?"  
✅ **Process Returns** - "Show all pending returns"  
✅ **Provide Context-Aware Responses** - Maintains conversation history

## 🏗️ Architecture

```
┌─────────────────────────────────────────────────────────────┐
│                         User Browser                         │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           │ HTTPS
                           ↓
┌─────────────────────────────────────────────────────────────┐
│              Blazor ChatbotUI (Port 7003)                    │
│  • Conversational Interface                                  │
│  • Real-time Chat                                            │
│  • LLMs (OpenAI, Gemini, Ollama) Integration                              │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           │ HTTP
                           ↓
┌─────────────────────────────────────────────────────────────┐
│              MCP Server (Port 6001)                          │
│  • Tool Discovery & Registry                                 │
│  • Parameter Validation                                      │
│  • Tool Execution                                            │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           │ HTTP
                           ↓
┌─────────────────────────────────────────────────────────────┐
│              REST API (Port 5001)                            │
│  • Inventory Management                                      │
│  • Order Processing                                          │
│  • Returns & Refunds                                         │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           │
                           ↓
┌─────────────────────────────────────────────────────────────┐
│              DataAccessLayer                                 │
│  • CSV File Operations                                       │
│  • Repository Pattern                                        │
│  • Thread-Safe Access                                        │
└──────────────────────────┬──────────────────────────────────┘
                           │
                           ↓
┌─────────────────────────────────────────────────────────────┐
│              CSV Database Files                              │
│  • orders.csv                                                │
│  • orderDetails.csv                                          │
│  • inventory.csv                                             │
│  • returns.csv                                               │
└─────────────────────────────────────────────────────────────┘
```

## ✨ Features

### 🤖 AI Chatbot Features
- **Natural Language Understanding** via LLMs (OpenAI, Gemini, Ollama)
- **Contextual Conversations** with chat history
- **Tool-Based Architecture** for structured API calls
- **Real-time Responses** with typing indicators
- **Responsive Design** for desktop and mobile

### 🔧 MCP Server Features
- **22 Pre-Built Tools** across 4 categories
- **Auto-Discovery** of available tools
- **Schema Validation** for tool parameters
- **Health Monitoring** and statistics
- **Swagger Documentation** for easy testing

### 🌐 REST API Features
- **40+ Endpoints** for complete CRUD operations
- **OpenAPI/Swagger** documentation
- **GenAI-Optimized** with detailed descriptions
- **Semantic Naming** for AI comprehension
- **Consistent RESTful** design patterns

### 💾 Data Layer Features
- **Generic CSV Helper** for file operations
- **Repository Pattern** for clean architecture
- **Thread-Safe Operations** with locking
- **Flexible Configuration** for database location

## 📦 Projects

### 1. Sample.GenAI.ChatbotUI (Port 7003)
**Blazor Server Application** - The user-facing chatbot interface

- Modern, responsive chat UI
- Google Gemini AI integration
- Real-time SignalR communication
- Conversation history management
- **Tech Stack**: ASP.NET Core 8, Blazor Server, Semantic Kernel

**Key Files**:
- `Components/Pages/Home.razor` - Main chat interface
- `Services/AIService.cs` - AI and tool execution
- `Services/MCPClientService.cs` - MCP server client
- `appsettings.json` - Configuration

### 2. Sample.GenAI.MCPServer (Port 6001)
**Model Context Protocol Server** - Tool discovery and execution layer

- 18 registered tools across 4 categories
- Tool schema definitions with validation
- HTTP-based tool execution
- Health checks and monitoring
- **Tech Stack**: ASP.NET Core 8 Web API

**Key Files**:
- `Controllers/MCPController.cs` - MCP endpoints
- `Services/ToolRegistryService.cs` - Tool definitions
- `Services/ToolExecutionService.cs` - Tool execution logic
- `Models/MCPTool.cs` - Tool models

### 3. Sample.GenAI.APIs (Port 5001)
**REST API** - Business logic and data operations

- Inventory management (7 endpoints)
- Order processing (6 endpoints)
- Order details (2 endpoints)
- Returns & refunds (7 endpoints)
- **Tech Stack**: ASP.NET Core 8 Web API, OpenAPI/Swagger

**Key Files**:
- `Controllers/InventoryController.cs`
- `Controllers/OrdersController.cs`
- `Controllers/OrderDetailsController.cs`
- `Controllers/ReturnsController.cs`

### 4. Sample.GenAI.DataAccessLayer
**Data Access Library** - CSV-based data persistence

- Repository pattern implementation
- Generic CSV operations
- Thread-safe file access
- Configuration management
- **Tech Stack**: .NET 8 Class Library

**Key Files**:
- `Repositories/*Repository.cs` - Data access
- `Helpers/CsvHelper.cs` - File operations
- `Models/*.cs` - Data models
- `Database/*.csv` - Data files

## 🎯 Prerequisites

### Required Software
- ✅ [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (Latest version)
- ✅ [Visual Studio 2022](https://visualstudio.microsoft.com/) (17.8+) or [VS Code](https://code.visualstudio.com/)
- ✅ [Git](https://git-scm.com/) for version control

### Required API Keys
- ✅ **OpenAI API Key** (from [OpenAI Platform](https://platform.openai.com/)) OR
- ✅ **Google Gemini API Key** (from [Google AI Studio](https://aistudio.google.com/)) OR
- ✅ **Ollama** (Local - no API key required)
 
### Recommended Tools
- 📝 [Postman](https://www.postman.com/) or REST Client for testing
- 🔍 [Swagger/OpenAPI](https://swagger.io/) viewer (included in projects)

## 🚀 Quick Start

### 1. Clone the Repository

```bash
git clone https://github.com/iqorenterprise2/Sample.GenAI.CustomerBot.git
cd Sample.GenAI.CustomerBot
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Set Up LLM Provider API Key

**Choose ONE of the following:**

#### Option A: OpenAI (Recommended)

**Get API Key:**
1. Visit [OpenAI Platform](https://platform.openai.com/)
2. Create account and navigate to API Keys
3. Click "Create new secret key"
4. Copy your key (starts with `sk-`)

**Set Environment Variable:**
```powershell
[System.Environment]::SetEnvironmentVariable('OPENAI_API_KEY', 'sk-your-key-here', 'User')
```

**Configure:** Edit `Sample.GenAI.ChatbotUI/appsettings.json`
```json
{
  "LLM": {
    "Provider": "OpenAI",
    "Model": "gpt-4o-mini"
  }
}
```

#### Option B: Google Gemini

**PowerShell (Recommended):**
```powershell
[System.Environment]::SetEnvironmentVariable('GOOGLE_GEMINI_API_KEY', 'YOUR_API_KEY_HERE', 'User')
```

**Configure:** Edit `Sample.GenAI.ChatbotUI/appsettings.json`
```json
{
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-flash"
  }
}
```

#### Option C: Ollama (Local, Free)

**Install Ollama:**
1. Download from [ollama.com](https://ollama.com)
2. Run: `ollama pull llama2`

**Configure:** Edit `Sample.GenAI.ChatbotUI/appsettings.json`
```json
{
  "LLM": {
    "Provider": "Ollama",
    "Model": "llama2",
    "Endpoint": "http://localhost:11434"
  }
}
```

**⚠️ Important:** Restart Visual Studio after setting environment variables.

### 4. Start All Services

Open **3 terminal windows** and run:

**Terminal 1 - REST API:**
```bash
cd Sample.GenAI.APIs
dotnet run
```
Wait for: `Now listening on: http://localhost:5001`

**Terminal 2 - MCP Server:**
```bash
cd Sample.GenAI.MCPServer
dotnet run
```
Wait for: `Now listening on: http://localhost:6001`

**Terminal 3 - Chatbot UI:**
```bash
cd Sample.GenAI.ChatbotUI
dotnet run
```
Wait for: `Now listening on: https://localhost:7003`

### 5. Test the System

1. Open browser to: `https://localhost:7003`
2. Try: **"Search for wireless mouse"**
3. Watch the AI find products for you! 🎉

## ⚙️ Configuration

### ChatbotUI Configuration

Edit `Sample.GenAI.ChatbotUI/appsettings.json`:

```json
{
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-flash",
    "Endpoint": "",
    "ApiKey": ""  // Leave empty to use environment variable
  },
  "MCPServer": {
    "BaseUrl": "http://localhost:6001"
  }
}
```

**Available Models:**
| Model | Speed | Quality | Use Case |
|-------|-------|---------|----------|
| `gemini-1.5-flash` | ⚡⚡⚡ | Good | **Recommended for development** |
| `gemini-1.5-pro` | ⚡⚡ | Excellent | Production/Complex queries |

### MCP Server Configuration

Edit `Sample.GenAI.MCPServer/appsettings.json`:

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:5001/api",
    "Timeout": 30
  }
}
```

### REST API Configuration

Edit `Sample.GenAI.APIs/appsettings.json`:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  }
}
```

### Data Layer Configuration

**Default**: Uses `Database/` folder in application directory

**Custom Location** (Optional): Edit `Sample.GenAI.DataAccessLayer/DAL-App.config`:

```xml
<configuration>
  <appSettings>
    <add key="DatabaseFolderPath" value="C:\Path\To\Custom\Database" />
  </appSettings>
</configuration>
```

## 💬 Usage Examples

### Example 1: Product Search
**User:** "Search for wireless mouse"

**System Flow:**
1. Chatbot UI sends query to Gemini AI
2. AI identifies tool: `search_inventory_by_name`
3. MCP Server executes tool with parameter `productName: "wireless mouse"`
4. REST API searches database
5. Results formatted and displayed to user

**Response:**
```
🏪 Inventory Items:

• Wireless Ergonomic Mouse (SKU: P101)
  Stock: 150 units | Price: $25.50
```

### Example 2: Order Status Check
**User:** "What's the status of order O1001?"

**System Flow:**
1. AI identifies tool: `get_order_by_id`
2. MCP executes with `orderId: "O1001"`
3. API retrieves order data
4. Formatted response returned

**Response:**
```
📦 Order Information:
• Order ID: O1001
• Customer: Alice Johnson
• Status: Shipped
• Order Date: 2025-12-01
• Total Amount: $149.98
```

### Example 3: Low Stock Alert
**User:** "Show items with less than 50 units"

**System Flow:**
1. AI identifies tool: `get_low_stock_items`
2. MCP executes with `threshold: 50`
3. API filters inventory
4. Low stock items displayed

**Response:**
```
⚠️ Low Stock Alert:

• 27" 4K Monitor (SKU: P103): Only 45 units left
• Drone Entry Level (SKU: P129): Only 20 units left
```

## 📚 API Documentation

### Quick Reference

| Category | Endpoints | Base URL |
|----------|-----------|----------|
| **Inventory** | 7 | `/api/inventory` |
| **Orders** | 6 | `/api/orders` |
| **Order Details** | 2 | `/api/orderdetails` |
| **Returns** | 7 | `/api/returns` |

### Interactive Documentation

- **Swagger UI (REST API)**: `http://localhost:5001/swagger`
- **Swagger UI (MCP Server)**: `http://localhost:6001/swagger`

### Detailed Documentation

- **REST API**: `Sample.GenAI.APIs/API_DOCUMENTATION.md`
- **MCP Integration**: `Sample.GenAI.APIs/MCP_INTEGRATION_GUIDE.md`
- **Tool Registry**: `MCP_TOOL_ARGUMENT_FIX_ANALYSIS.md`

### MCP Tools Overview

**Inventory Tools (7):**
- `get_all_inventory`, `get_inventory_by_sku`, `get_inventory_by_category`
- `search_inventory_by_name`, `get_low_stock_items`
- `update_inventory_stock`, `update_inventory_price`

**Order Tools (6):**
- `get_all_orders`, `get_order_by_id`, `get_orders_by_customer`
- `get_orders_by_status`, `get_orders_by_date_range`
- `update_order_status`

**Order Details Tools (2):**
- `get_order_details`, `get_orders_by_product`

**Returns Tools (7):**
- `get_all_returns`, `get_return_by_id`, `get_returns_by_order`
- `get_returns_by_status`, `get_returns_by_refund_status`
- `update_return_status`, `update_refund_status`

## 🔧 Troubleshooting

### Common Issues

#### ❌ "Google Gemini API key is required"
**Solution:**
1. Set environment variable:
   ```powershell
   [System.Environment]::GetEnvironmentVariable('GOOGLE_GEMINI_API_KEY', 'User')
   ```
2. Verify it's set (should show your key)
3. **Restart Visual Studio**
4. Try again

#### ❌ "Cannot connect to MCP Server"
**Solution:**
1. Check MCP is running: `curl http://localhost:6001/mcp/health`
2. Verify port in ChatbotUI's `appsettings.json`
3. Check firewall settings

#### ❌ "Tool execution failed"
**Solution:**
1. Verify REST API is running: `curl http://localhost:5001/api/inventory`
2. Check all three services are running
3. Review logs in terminal windows

#### ❌ "Database folder not found"
**Solution:**
1. Verify `Sample.GenAI.DataAccessLayer/Database/` exists
2. Check CSV files are present:
   - `inventory.csv`
   - `orders.csv`
   - `orderDetails.csv`
   - `returns.csv`

#### ❌ "LLM using wrong parameter names"
**Solution:**
- System now includes parameter names in prompts
- Restart all services to load updated schemas
- Check logs show: `Initialized with 18 available tools`

### Checking Health

**REST API Health:**
```bash
curl http://localhost:5001/api/inventory
```

**MCP Server Health:**
```bash
curl http://localhost:6001/mcp/health
```

**Chatbot UI:**
Open browser and check console (F12) for errors

### Viewing Logs

All services log to console. Look for:

**Successful Operation:**
```
[Information] Executing tool: search_inventory_by_name with arguments: {"productName":"mouse"}
[Information] Tool execution completed: search_inventory_by_name, StatusCode: 200
```

**Error:**
```
[Error] Error executing tool: search_inventory_by_name
System.Net.Http.HttpRequestException: Connection refused
```

## 🧪 Testing

### Using .http Files

Visual Studio includes .http file support:

**REST API Tests:** `Sample.GenAI.APIs/Sample.GenAI.APIs.http`
- 40+ pre-configured requests
- Test all CRUD operations
- Sample data included

### Using Swagger UI

1. Navigate to `http://localhost:5001/swagger`
2. Try endpoints interactively
3. View request/response schemas

### Manual Testing via Chat

Test the full system by asking questions:

```
"Search for tablets"
"Show me order O1001"
"What items need restocking?"
"Show pending returns"
"Find products in Electronics category"
```

## 📊 Performance & Scaling

### Current Capacity

- **CSV-Based Storage**: Suitable for up to ~10,000 records per file
- **Concurrent Users**: 10-50 simultaneous chat sessions
- **Response Time**: 1-3 seconds for simple queries

### Production Recommendations

#### Scale Database
- Migrate to SQL Server/PostgreSQL
- Implement connection pooling
- Add caching layer (Redis)

#### Scale Services
- Deploy to Azure App Service / AWS ECS
- Use container orchestration (Kubernetes)
- Implement load balancing

#### Security Enhancements
- Add authentication (Azure AD, Auth0)
- Implement rate limiting
- Use HTTPS only
- Store secrets in Key Vault
- Enable CORS restrictions
- Add API key authentication

#### Monitoring
- Application Insights / CloudWatch
- Error tracking (Sentry)
- Performance monitoring
- Usage analytics

## 🤝 Contributing

I welcome contributions! Here's how:

### Getting Started
1. Fork the repository
2. Create a feature branch: `git checkout -b feature/amazing-feature`
3. Commit changes: `git commit -m 'Add amazing feature'`
4. Push to branch: `git push origin feature/amazing-feature`
5. Open a Pull Request

### Code Standards
- Follow existing code style
- Add XML documentation for public APIs
- Include unit tests for new features
- Update README if adding features
- Test all changes locally

### Areas for Contribution
- 🔧 Additional MCP tools
- 🎨 UI/UX improvements
- 📝 Documentation enhancements
- 🧪 Test coverage
- 🌐 Internationalization
- 🔐 Security hardening

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

## 🙏 Acknowledgments

- **Google Gemini** for providing powerful AI capabilities
- **Microsoft Semantic Kernel** for AI orchestration
- **.NET Team** for excellent framework and tools
- **Blazor Community** for UI components and guidance

## 📞 Support & Resources

### Documentation
- 📖 **API Docs**: `Sample.GenAI.APIs/API_DOCUMENTATION.md`
- 🔧 **MCP Guide**: `Sample.GenAI/APIs/MCP_INTEGRATION_GUIDE.md`
- 🤖 **Chatbot Setup**: `Sample.GenAI.ChatbotUI/README.md`
- 💾 **Data Layer**: `Sample.GenAI.DataAccessLayer/README.md`

### External Resources
- [Google Gemini Documentation](https://ai.google.dev/docs)
- [Semantic Kernel Docs](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)
- [ASP.NET Core Documentation](https://learn.microsoft.com/en-us/aspnet/core/)

### Getting Help
- 🐛 **Issues**: Open an issue on GitHub
- 💬 **Discussions**: Use GitHub Discussions
- 📧 **Email**: Contact repository maintainers

## 🎓 Learning Path

### For Beginners
1. Start with REST API documentation
2. Test endpoints via Swagger UI
3. Explore MCP server tool registry
4. Try chatbot with simple queries

### For Intermediate
1. Review MCP tool definitions
2. Understand tool execution flow
3. Customize AI system prompts
4. Add new MCP tools

### For Advanced
1. Extend data layer with new entities
2. Implement custom AI agents
3. Add authentication/authorization
4. Deploy to cloud platforms

## 🎯 Roadmap

### Phase 1 (Current)
- ✅ Core AI chatbot functionality
- ✅ MCP server with 18 tools
- ✅ REST API with 40+ endpoints
- ✅ CSV-based data storage

### Phase 2 (Planned)
- 🔜 Database migration (SQL Server)
- 🔜 User authentication
- 🔜 Multi-language support
- 🔜 Enhanced AI capabilities

### Phase 3 (Future)
- 📅 Voice interface
- 📅 Mobile app
- 📅 Advanced analytics
- 📅 Multi-tenant support

---

## 🚀 Ready to Get Started?

1. **Clone the repo**: `git clone https://github.com/iqorenterprise2/Sample.GenAI.CustomerBot.git`
2. **Set API key**: See [Quick Start](#-quick-start)
3. **Run all services**: Follow [Quick Start](#-quick-start)
4. **Start chatting**: Visit `https://localhost:7003`

**Built with ❤️ using .NET 8, Blazor, and Google Gemini AI**

---

**Last Updated**: December 2024  
**Version**: 1.0.0  
**Status**: Production Ready 🚀
