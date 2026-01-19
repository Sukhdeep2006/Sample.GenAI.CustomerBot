# ?? Customer Support Chatbot UI

A modern, web-based chatbot interface powered by Google Gemini AI and integrated with the MCP Server for intelligent customer support.

## ? Features

- ?? Modern Chat Interface with smooth animations
- ?? Google Gemini AI for natural language understanding  
- ?? MCP Integration for tool execution
- ? Real-time responses with typing indicators
- ?? Responsive design for all devices
- ?? Conversation history with context
- ?? Quick suggestion buttons

## ?? Quick Start

### Prerequisites

1. ? .NET 8 SDK installed
2. ? Google Gemini API Key from [Google AI Studio](https://aistudio.google.com/)
3. ? MCP Server running on `http://localhost:6001`
4. ? REST API running on `http://localhost:5001`

### Step 1: Get Your LLM Provider API Key

**Choose ONE provider:**

#### Option A: OpenAI (Recommended)

1. Visit [OpenAI Platform](https://platform.openai.com/)
2. Sign in and navigate to **API Keys**
3. Click **"Create new secret key"**
4. Copy your API key (starts with `sk-`)

#### Option B: Google Gemini

1. Visit [Google AI Studio](https://aistudio.google.com/)
2. Sign in with your Google account
3. Click **"Get API key"** in the left sidebar
4. Click **"Create API key"** and select a Google Cloud project (or create a new one)
5. Copy your API key (starts with `AIza`)

#### Option C: Ollama (Local, Free)

1. Download Ollama from [ollama.com](https://ollama.com)
2. Install and run: `ollama pull llama2`
3. Start server: `ollama serve`
4. No API key needed!

### Step 2: Configure the API Key (Choose ONE Method)

#### For OpenAI:

**Environment Variable (Recommended):**
```powershell
[System.Environment]::SetEnvironmentVariable('OPENAI_API_KEY', 'sk-your-key-here', 'User')
```

**Or via appsettings.json (Development Only):**
```json
{
  "LLM": {
    "Provider": "OpenAI",
    "Model": "gpt-4o-mini",
    "ApiKey": "sk-your-key-here"
  }
}
```

#### For Google Gemini:

**Environment Variable (Recommended):**
```powershell
[System.Environment]::SetEnvironmentVariable('GOOGLE_GEMINI_API_KEY', 'YOUR_ACTUAL_API_KEY_HERE', 'User')
```

**Or via appsettings.json (Development Only):**
```json
{
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-flash",
    "ApiKey": "YOUR_ACTUAL_API_KEY_HERE"
  }
}
```

#### For Ollama:

No API key needed! Just configure:
```json
{
  "LLM": {
    "Provider": "Ollama",
    "Model": "llama2",
    "Endpoint": "http://localhost:11434"
  }
}
```

**?? Important:** After setting environment variables, **restart Visual Studio** to pick up the change.

### Step 3: Configure Your LLM Settings

Edit `appsettings.json` to configure the provider and model:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-flash",
    "Endpoint": "",
    "ApiKey": ""
  },
  "MCPServer": {
    "BaseUrl": "http://localhost:6001"
  }
}
```

#### Available Models

**OpenAI:**
| Model | Speed | Quality | Use Case |
|-------|-------|---------|----------|
| `gpt-4o-mini` | ??? | Excellent | **Recommended for development** |
| `gpt-4o` | ?? | Outstanding | Production |
| `gpt-3.5-turbo` | ??? | Good | Budget option |

**Google Gemini:**
| Model | Speed | Quality | Use Case | Cost |
|-------|-------|---------|----------|------|
| `gemini-1.5-flash` | ??? | Good | **Recommended for development** | Free tier available |
| `gemini-1.5-pro` | ?? | Excellent | Production/complex queries | Higher cost |
| `gemini-1.0-pro` | ?? | Good | Legacy support | Free tier available |

**Ollama (Local):**
| Model | Speed | Quality | Use Case |
|-------|-------|---------|----------|
| `llama2` | ?? | Good | General purpose |
| `mistral` | ??? | Good | Fast responses |
| `codellama` | ?? | Good | Code-focused |

**Recommendation:**
- **OpenAI gpt-4o-mini** - Best balance of quality, speed, and cost
- **Gemini gemini-1.5-flash** - Most cost-effective (free tier)
- **Ollama llama2** - Best for privacy and offline use

### Step 4: Start All Required Services

**Terminal 1 - Start REST API:**
```bash
cd Sample.GenAI.APIs
dotnet run
```
Wait for: `Now listening on: http://localhost:5001`

**Terminal 2 - Start MCP Server:**
```bash
cd Sample.GenAI.MCPServer
dotnet run
```
Wait for: `Now listening on: http://localhost:6001`

**Terminal 3 - Start Chatbot UI:**
```bash
cd Sample.GenAI.ChatbotUI
dotnet run
```
Wait for: `Now listening on: https://localhost:7003`

### Step 5: Open and Test

1. Open your browser to: `https://localhost:7003` (or the URL shown in Terminal 3)
2. Try asking: **"Search for wireless mouse"**
3. The chatbot should respond with product information! ??

## ?? Example Questions to Try

Once everything is running, try these questions:

**Inventory Queries:**
- "Search for wireless mouse"
- "Show me all electronics"
- "What items are low in stock?"
- "Show me product P101"

**Order Queries:**
- "What's the status of order O1001?"
- "Show orders for customer Alice"
- "Show all pending orders"

**Returns Queries:**
- "Show me all pending returns"
- "What returns are for order O1001?"

## ??? Architecture

```
User ? Chatbot UI ? Gemini AI ? MCP Server ? REST API ? CSV Database
```

### Component Flow

1. **User** types a question in the chat interface
2. **Chatbot UI** sends the question to Gemini AI with tool descriptions
3. **Gemini AI** determines which tool to call and returns a tool call
4. **Chatbot UI** sends the tool call to **MCP Server**
5. **MCP Server** executes the tool by calling the **REST API**
6. **REST API** queries the **CSV Database** and returns data
7. **MCP Server** returns formatted results to **Chatbot UI**
8. **Chatbot UI** displays the answer to the user

## ?? Project Structure

```
Sample.GenAI.ChatbotUI/
??? Components/
?   ??? Layout/
?   ?   ??? MainLayout.razor       # Main layout
?   ??? Pages/
?   ?   ??? Home.razor              # Chat interface
?   ??? App.razor
?   ??? Routes.razor
??? Configuration/
?   ??? Settings.cs                 # LLM & MCP settings
??? Models/
?   ??? ChatModels.cs               # Chat message models
??? Services/
?   ??? AIService.cs                # Gemini AI integration & tool handling
?   ??? ChatService.cs              # Chat orchestration
?   ??? MCPClientService.cs         # MCP Server client
??? Properties/
?   ??? launchSettings.json         # Debug configuration
??? wwwroot/
?   ??? app.css                     # Styles
??? appsettings.json                # Configuration
??? Program.cs                      # Application startup
```

## ?? Customization

### Changing the AI Model

Edit `appsettings.json`:
```json
{
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-pro",  // Change this line
    "Endpoint": "",
    "ApiKey": ""
  }
}
```

### Switching to Local Ollama (Alternative to Gemini)

If you have Ollama installed locally:

1. **Install Ollama** from [ollama.com](https://ollama.com)
2. **Pull a model:** `ollama pull gemma2:2b`
3. **Update `appsettings.json`:**
```json
{
  "LLM": {
    "Provider": "Ollama",
    "Model": "gemma2:2b",
    "Endpoint": "http://localhost:11434",
    "ApiKey": ""
  }
}
```

### Customizing Styles

Edit `wwwroot/app.css` to change:
- Colors and themes
- Chat bubble styles
- Fonts and typography
- Animation effects

### Adding More Quick Suggestions

Edit `Components/Pages/Home.razor` and add buttons in the welcome section:
```razor
<button @onclick='() => SendMessage("Your custom question")' 
        class="btn btn-outline-primary btn-sm">
    Your Question
</button>
```

## ?? Troubleshooting

### ? "Google Gemini API key is required" Error

**Solution:**
1. Verify you set the environment variable correctly:
   ```powershell
   [System.Environment]::GetEnvironmentVariable('GOOGLE_GEMINI_API_KEY', 'User')
   ```
2. Restart Visual Studio after setting the environment variable
3. Or add the key directly to `appsettings.json` (development only)

### ? "Cannot connect to MCP Server" Error

**Solution:**
1. Check MCP Server is running: `curl http://localhost:6001/mcp/health`
2. Verify port in `appsettings.json` ? `MCPServer.BaseUrl`
3. Check firewall isn't blocking port 6001

### ? "Tool execution failed" Error

**Solution:**
1. Verify REST API is running: `curl http://localhost:5001/api/inventory`
2. Check MCP Server logs for detailed error messages
3. Ensure Database folder exists in `Sample.GenAI.DataAccessLayer/Database/`

### ? Chat Not Responding

**Solution:**
1. Open browser console (F12) and check for JavaScript errors
2. Check all three services are running (API, MCP, UI)
3. Review logs in all terminal windows
4. Try refreshing the page

### ? "LLM using wrong parameter names"

**Solution:**
1. Restart the application to load updated tool schemas
2. Check logs show: `Initialized with X available tools`
3. The system prompt now includes exact parameter names

## ? Performance Tips

- **Use `gemini-1.5-flash`** for faster responses (recommended)
- **Clear chat history** periodically to reduce context size
- **MCP Server caches** tool definitions for better performance
- **Monitor API quotas** in Google AI Studio

## ?? Security Best Practices

### Development Mode (Current Setup)
- ? No authentication required
- ?? API keys in environment variables or config files
- ? Running on localhost only

### Production Recommendations
- ?? Store API keys in **Azure Key Vault** or **AWS Secrets Manager**
- ?? Add user **authentication** (Azure AD, Auth0, etc.)
- ?? Implement **rate limiting** to prevent abuse
- ?? Use **HTTPS only** (remove HTTP URLs)
- ?? Add **CORS restrictions** to specific domains
- ?? Enable **logging and monitoring** (Application Insights)
- ?? Implement **API key rotation** policies

## ?? Monitoring

### View Logs

**Chatbot UI Logs:**
```
[Information] Using Google Gemini API key from environment variable
[Information] Initialized with 18 available tools
[Information] Sending request to LLM with 1234 characters
[Information] Executing tool: search_inventory_by_name with arguments: {"productName":"wireless mouse"}
```

### Health Checks

**MCP Server Health:**
```bash
curl http://localhost:6001/mcp/health
```

**API Health:**
```bash
curl http://localhost:5001/api/inventory
```

## ?? Additional Documentation

- **GOOGLE_GEMINI_SETUP_GUIDE.md** - Detailed Gemini setup instructions
- **LLM_PARAMETER_NAME_FIX.md** - Understanding tool parameter mappings
- **MCP_TOOL_ARGUMENT_FIX_ANALYSIS.md** - Tool argument troubleshooting
- **SEARCH_BY_PRODUCT_NAME_UPDATE.md** - Search functionality details

## ?? Learning Resources

- [Google Gemini API Documentation](https://ai.google.dev/docs)
- [Semantic Kernel Documentation](https://learn.microsoft.com/en-us/semantic-kernel/)
- [Blazor Documentation](https://learn.microsoft.com/en-us/aspnet/core/blazor/)

## ? You're Ready!

Your AI-powered customer support chatbot can now:

? Answer questions about orders  
? Check inventory and stock levels  
? Process returns and refunds  
? Search for products  
? View customer order history  
? Provide intelligent, context-aware responses

**Happy Chatting!** ????

---

## ?? Configuration Reference

### Complete appsettings.json Example

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "LLM": {
    "Provider": "GoogleGemini",
    "Model": "gemini-1.5-flash",
    "Endpoint": "",
    "ApiKey": ""
  },
  "MCPServer": {
    "BaseUrl": "http://localhost:6001"
  }
}
```

### Environment Variables

| Variable | Purpose | Example |
|----------|---------|---------|
| `GOOGLE_GEMINI_API_KEY` | Gemini API authentication | `AIzaSy...` |
| `ASPNETCORE_ENVIRONMENT` | Runtime environment | `Development` or `Production` |

### Port Configuration

| Service | Default Port | Configuration Location |
|---------|-------------|------------------------|
| Chatbot UI | 7003 (HTTPS), 7001 (HTTP) | `Properties/launchSettings.json` |
| MCP Server | 6001 | `Sample.GenAI.MCPServer/appsettings.json` |
| REST API | 5001 | `Sample.GenAI.APIs/appsettings.json` |
