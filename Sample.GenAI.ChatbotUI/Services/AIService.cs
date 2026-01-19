using Microsoft.Extensions.Options;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using Microsoft.SemanticKernel.Connectors.Google;
using Sample.GenAI.ChatbotUI.Configuration;
using Sample.GenAI.ChatbotUI.Models;
using System.Text.Json;

namespace Sample.GenAI.ChatbotUI.Services;

public class AIService
{
    private readonly LLMSettings _settings;
    private readonly MCPClientService _mcpClient;
    private readonly ILogger<AIService> _logger;
    private Kernel? _kernel;
    private IChatCompletionService? _chatService;
    private List<MCPTool> _availableTools = new();

    public AIService(
        IOptions<LLMSettings> settings,
        MCPClientService mcpClient,
        ILogger<AIService> logger)
    {
        _settings = settings.Value;
        _mcpClient = mcpClient;
        _logger = logger;
    }

    public async Task InitializeAsync()
    {
        var builder = Kernel.CreateBuilder();

        if (_settings.Provider.Equals("Ollama", StringComparison.OrdinalIgnoreCase))
        {
            _logger.LogInformation("Initializing Ollama at {Endpoint} with model {Model}", _settings.Endpoint, _settings.Model);
            
            #pragma warning disable SKEXP0010
            builder.AddOpenAIChatCompletion(
                modelId: _settings.Model,
                apiKey: "not-needed",
                endpoint: new Uri($"{_settings.Endpoint}/v1"));
            #pragma warning restore SKEXP0010
        }
        else if (_settings.Provider.Equals("GoogleGemini", StringComparison.OrdinalIgnoreCase))
        {
            var apiKey = _settings.ApiKey;
            
            // If ApiKey is not in appsettings, try to get it from environment variable
            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = Environment.GetEnvironmentVariable("GOOGLE_GEMINI_API_KEY");
                _logger.LogInformation("Using Google Gemini API key from environment variable");
            }
            
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("Google Gemini API key is required. Set GOOGLE_GEMINI_API_KEY environment variable or add it to appsettings.json");
            }

            _logger.LogInformation("Initializing Google Gemini with model {Model}", _settings.Model);
            
            #pragma warning disable SKEXP0070
            builder.AddGoogleAIGeminiChatCompletion(
                modelId: _settings.Model,
                apiKey: apiKey);
            #pragma warning restore SKEXP0070
        }
        else if (_settings.Provider.Equals("OpenAI", StringComparison.OrdinalIgnoreCase))
        {
            var apiKey = _settings.ApiKey;
            
            // If ApiKey is not in appsettings, try to get it from environment variable
            if (string.IsNullOrEmpty(apiKey))
            {
                apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
                _logger.LogInformation("Using OpenAI API key from environment variable");
            }
            
            if (string.IsNullOrEmpty(apiKey))
            {
                throw new InvalidOperationException("OpenAI API key is required. Set OPENAI_API_KEY environment variable or add it to appsettings.json");
            }

            _logger.LogInformation("Initializing OpenAI with model {Model}", _settings.Model);
            
            builder.AddOpenAIChatCompletion(
                modelId: _settings.Model,
                apiKey: apiKey);
        }
        else
        {
            throw new InvalidOperationException($"Unsupported LLM provider: {_settings.Provider}. Supported providers: Ollama, GoogleGemini, OpenAI");
        }

        _kernel = builder.Build();
        _chatService = _kernel.GetRequiredService<IChatCompletionService>();
        
        // Load available tools from MCP server
        try
        {
            _availableTools = await _mcpClient.GetAvailableToolsAsync();
            _logger.LogInformation("Initialized with {ToolCount} available tools", _availableTools.Count);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Could not load tools from MCP server. Tool execution will be unavailable.");
            _availableTools = new List<MCPTool>();
        }
    }

    public async Task<string> GetResponseAsync(string userMessage, ChatSession session)
    {
        if (_chatService == null)
        {
            await InitializeAsync();
        }

        try
        {
            // Build conversation history for context
            var conversationContext = BuildConversationContext(session);
            
            // Create the prompt with tool information
            var systemPrompt = BuildSystemPrompt();
            var fullPrompt = $"{systemPrompt}\n\nConversation history:\n{conversationContext}\n\nUser: {userMessage}\n\nAssistant:";

            _logger.LogInformation("Sending request to LLM with {MessageLength} characters", fullPrompt.Length);

            var chatHistory = new ChatHistory();
            chatHistory.AddUserMessage(fullPrompt);

            var response = await _chatService!.GetChatMessageContentAsync(chatHistory);
            var aiResponse = response.Content ?? "I'm sorry, I couldn't generate a response.";

            _logger.LogInformation("Received response from LLM: {ResponseLength} characters", aiResponse.Length);

            // Check if the response contains tool calls
            var toolCallResponse = await ProcessToolCallsIfNeeded(aiResponse, userMessage);
            
            return toolCallResponse ?? aiResponse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting response from LLM");
            return $"I encountered an error: {ex.Message}. Please try again.";
        }
    }

    private string BuildSystemPrompt()
    {
        var toolsDescription = string.Join("\n\n", _availableTools.Select(t =>
        {
            var toolInfo = $"**{t.Name}**\n{t.Description}";
            
            // Add parameter information
            if (t.InputSchema?.Properties != null && t.InputSchema.Properties.Any())
            {
                var parameters = string.Join(", ", t.InputSchema.Properties.Select(p =>
                {
                    var isRequired = t.InputSchema.Required?.Contains(p.Key) == true;
                    var requiredMarker = isRequired ? " (required)" : " (optional)";
                    return $"{p.Key}{requiredMarker}: {p.Value.Description}";
                }));
                toolInfo += $"\n  Parameters: {parameters}";
            }
            else
            {
                toolInfo += "\n  Parameters: none";
            }
            
            return toolInfo;
        }));

        return $@"You are a helpful customer support assistant for an e-commerce system. You can help customers with:
                - Order inquiries and status checks
                - Inventory and product information
                - Return and refund processing
                - General customer service questions

                Available tools you can use:
                {toolsDescription}

                When a user asks a question that requires data from the system, identify which tool to use and format your response as:
                TOOL_CALL: {{""tool"": ""tool_name"", ""arguments"": {{}}}}

                IMPORTANT: Use the EXACT parameter names shown above for each tool. Do not substitute or guess parameter names.

                For example:
                - If user asks ""What's the status of order O1001?"" respond with: TOOL_CALL: {{""tool"": ""get_order_by_id"", ""arguments"": {{""orderId"": ""O1001""}}}}
                - If user asks ""What products are low in stock?"" respond with: TOOL_CALL: {{""tool"": ""get_low_stock_items"", ""arguments"": {{""threshold"": 10}}}}
                - If user asks ""Search for tablets"" respond with: TOOL_CALL: {{""tool"": ""search_inventory_by_name"", ""arguments"": {{""productName"": ""tablets""}}}}

                After receiving tool results, explain them in a friendly, conversational way in a human readable format. Never provide the code, screen shots or the tables as a response to the user.

                Be helpful, professional, and concise in your responses.";
    }

    private string BuildConversationContext(ChatSession session)
    {
        var lastMessages = session.Messages.TakeLast(10).ToList();
        var context = string.Join("\n", lastMessages.Select(m => 
            $"{(m.IsUser ? "User" : "Assistant")}: {m.Content}"));
        return context;
    }

    private async Task<string?> ProcessToolCallsIfNeeded(string aiResponse, string originalQuery)
    {
        // Check if the response contains a tool call
        if (aiResponse.Contains("TOOL_CALL:", StringComparison.OrdinalIgnoreCase))
        {
            try
            {
                // Extract the JSON part after TOOL_CALL:
                var toolCallStart = aiResponse.IndexOf("{", StringComparison.Ordinal);
                var toolCallEnd = aiResponse.LastIndexOf("}", StringComparison.Ordinal);
                
                if (toolCallStart >= 0 && toolCallEnd > toolCallStart)
                {
                    var toolCallJson = aiResponse.Substring(toolCallStart, toolCallEnd - toolCallStart + 1);
                    
                    _logger.LogInformation("Extracted tool call JSON: {ToolCallJson}", toolCallJson);
                    
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };
                    
                    var toolCall = JsonSerializer.Deserialize<ToolCallInfo>(toolCallJson, options);

                    if (toolCall != null && !string.IsNullOrEmpty(toolCall.Tool))
                    {
                        _logger.LogInformation("Executing tool: {ToolName} with arguments: {Arguments}", 
                            toolCall.Tool, JsonSerializer.Serialize(toolCall.Arguments));
                        
                        var result = await _mcpClient.ExecuteToolAsync(toolCall.Tool, toolCall.Arguments);
                        
                        if (result.Success)
                        {
                            // First try custom formatting
                            var formattedResult = FormatToolResult(toolCall.Tool, result.Data);
                            
                            // If no custom format available, use LLM to generate human-readable response
                            if (formattedResult.Contains("```json"))
                            {
                                _logger.LogInformation("Using LLM to format tool result for better readability");
                                formattedResult = await GenerateHumanReadableResponse(originalQuery, toolCall.Tool, result.Data);
                            }
                            
                            return formattedResult;
                        }
                        else
                        {
                            return $"I tried to retrieve that information but encountered an error: {result.ErrorMessage}";
                        }
                    }
                    else
                    {
                        _logger.LogWarning("Tool call deserialization failed or tool name is empty. JSON: {Json}", toolCallJson);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing tool call");
                return "I tried to retrieve that information but encountered an error processing the request.";
            }
        }

        return null; // No tool call detected
    }

    private async Task<string> GenerateHumanReadableResponse(string userQuery, string toolName, object? data)
    {
        try
        {
            var jsonData = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            
            var prompt = $@"The user asked: ""{userQuery}""

I executed the tool ""{toolName}"" and received this data:
{jsonData}

Please provide a friendly, human-readable response that:
1. Answers the user's question directly
2. Presents the data in an easy-to-read format (use bullet points, lists, or structured text)
3. Uses emojis appropriately for visual appeal (📦 for orders, 🏪 for inventory, ⚠️ for alerts, etc.)
4. Is concise but complete
5. Never shows raw JSON or code
6. If there are multiple items, list the most important details for each
7. End with a helpful follow-up question or suggestion if appropriate

Remember: Be conversational, friendly, and helpful!";

            var chatHistory = new ChatHistory();
            chatHistory.AddUserMessage(prompt);

            var response = await _chatService!.GetChatMessageContentAsync(chatHistory);
            return response.Content ?? jsonData;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error generating human-readable response from LLM");
            // Fallback to formatted JSON
            return FormatToolResult(toolName, data);
        }
    }
    private string FormatToolResult(string toolName, object? data)
    {
        if (data == null) return "I found no data for that query.";

        try
        {
            var jsonString = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            var jsonElement = JsonSerializer.Deserialize<JsonElement>(jsonString);

            switch (toolName)
            {
                case "get_order_by_id":
                    return FormatOrderResult(jsonElement);
                
                case "get_all_inventory":
                case "get_inventory_by_category":
                case "search_inventory_by_name":
                case "get_inventory_by_sku":
                    return FormatInventoryList(jsonElement);
                
                case "get_low_stock_items":
                    return FormatLowStockResult(jsonElement);
                
                case "get_order_details":
                    return FormatOrderDetailsResult(jsonElement);
                
                case "get_orders_by_customer":
                case "get_all_orders":
                case "get_orders_by_status":
                case "get_orders_by_date_range":
                    return FormatCustomerOrdersResult(jsonElement);
                
                case "get_all_returns":
                case "get_returns_by_order":
                case "get_returns_by_status":
                case "get_returns_by_refund_status":
                case "get_return_by_id":
                    return FormatReturnsResult(jsonElement);
                
                default:
                    return $"Here's the information I found:\n```json\n{jsonString}\n```";
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error formatting tool result");
            return "I retrieved the information but had trouble formatting it. Please try again.";
        }
    }

    private string FormatReturnsResult(JsonElement returns)
    {
        // Handle single return object
        if (returns.ValueKind == JsonValueKind.Object)
        {
            var returnId = returns.GetProperty("returnID").GetString();
            var orderId = returns.GetProperty("orderID").GetString();
            var returnDate = returns.GetProperty("returnDate").GetString();
            var returnStatus = returns.GetProperty("returnStatus").GetString();
            var refundAmount = returns.GetProperty("refundAmount").GetString();
            var refundStatus = returns.GetProperty("refundStatus").GetString();

            return $@"🔄 Return Information:
• Return ID: {returnId}
• Order ID: {orderId}
• Return Date: {returnDate}
• Return Status: {returnStatus}
• Refund Amount: ${refundAmount}
• Refund Status: {refundStatus}

Is there anything else you'd like to know about this return?";
        }

        // Handle array of returns
        if (returns.ValueKind == JsonValueKind.Array && returns.GetArrayLength() == 0)
        {
            return "No returns found matching your criteria.";
        }

        var response = "🔄 Returns List:\n\n";
        var count = 0;
        
        foreach (var ret in returns.EnumerateArray())
        {
            if (count >= 10) break; // Limit to 10 items
            
            var returnId = ret.GetProperty("returnID").GetString();
            var orderId = ret.GetProperty("orderID").GetString();
            var returnStatus = ret.GetProperty("returnStatus").GetString();
            var refundStatus = ret.GetProperty("refundStatus").GetString();
            var refundAmount = ret.GetProperty("refundAmount").GetString();
            var returnDate = ret.GetProperty("returnDate").GetString();

            var statusEmoji = refundStatus?.ToLower() switch
            {
                "pending" => "⏳",
                "processing" => "⚙️",
                "completed" => "✅",
                "failed" => "❌",
                _ => "🔄"
            };

            response += $"{statusEmoji} Return {returnId}\n";
            response += $"  • Order: {orderId}\n";
            response += $"  • Return Status: {returnStatus}\n";
            response += $"  • Refund: ${refundAmount} ({refundStatus})\n";
            response += $"  • Date: {returnDate}\n\n";
            
            count++;
        }

        if (returns.GetArrayLength() > 10)
        {
            response += $"...and {returns.GetArrayLength() - 10} more returns.";
        }

        return response;
    }

    private string FormatOrderResult(JsonElement order)
    {
        var orderId = order.GetProperty("orderID").GetString();
        var customerName = order.GetProperty("customerName").GetString();
        var status = order.GetProperty("status").GetString();
        var orderDate = order.GetProperty("orderDate").GetString();
        var totalAmount = order.GetProperty("totalAmount").GetString();

        return $@"📦 Order Information:
• Order ID: {orderId}
• Customer: {customerName}
• Status: {status}
• Order Date: {orderDate}
• Total Amount: ${totalAmount}

Is there anything specific you'd like to know about this order?";
    }

    private string FormatInventoryList(JsonElement items)
    {
        if (items.ValueKind == JsonValueKind.Array && items.GetArrayLength() == 0)
        {
            return "No items found matching your criteria.";
        }

        var response = "🏪 Inventory Items:\n\n";
        var count = 0;
        
        foreach (var item in items.EnumerateArray())
        {
            if (count >= 10) break; // Limit to 10 items
            
            var sku = item.GetProperty("productSKU").GetString();
            var name = item.GetProperty("productName").GetString();
            var stock = item.GetProperty("stockLevel").GetString();
            var price = item.GetProperty("unitPrice").GetString();

            response += $"• {name} (SKU: {sku})\n  Stock: {stock} units | Price: ${price}\n\n";
            count++;
        }

        if (items.GetArrayLength() > 10)
        {
            response += $"...and {items.GetArrayLength() - 10} more items.";
        }

        return response;
    }

    private string FormatLowStockResult(JsonElement items)
    {
        if (items.ValueKind == JsonValueKind.Array && items.GetArrayLength() == 0)
        {
            return "✅ Great news! All items are well-stocked.";
        }

        var response = "⚠️ Low Stock Alert:\n\n";
        
        foreach (var item in items.EnumerateArray())
        {
            var name = item.GetProperty("productName").GetString();
            var stock = item.GetProperty("stockLevel").GetString();
            var sku = item.GetProperty("productSKU").GetString();

            response += $"• {name} (SKU: {sku}): Only {stock} units left\n";
        }

        response += "\nThese items may need restocking soon.";
        return response;
    }

    private string FormatOrderDetailsResult(JsonElement details)
    {
        var response = "📋 Order Contents:\n\n";
        
        foreach (var detail in details.EnumerateArray())
        {
            var productName = detail.GetProperty("productName").GetString();
            var quantity = detail.GetProperty("quantity").GetString();
            var unitPrice = detail.GetProperty("unitPrice").GetString();

            response += $"• {productName}\n  Quantity: {quantity} | Unit Price: ${unitPrice}\n\n";
        }

        return response;
    }

    private string FormatCustomerOrdersResult(JsonElement orders)
    {
        if (orders.ValueKind == JsonValueKind.Array && orders.GetArrayLength() == 0)
        {
            return "No orders found for this customer.";
        }

        var response = "📦 Customer Orders:\n\n";
        
        foreach (var order in orders.EnumerateArray())
        {
            var orderId = order.GetProperty("orderID").GetString();
            var orderDate = order.GetProperty("orderDate").GetString();
            var status = order.GetProperty("status").GetString();
            var total = order.GetProperty("totalAmount").GetString();

            response += $"• Order {orderId}\n  Date: {orderDate} | Status: {status} | Total: ${total}\n\n";
        }

        return response;
    }

    private class ToolCallInfo
    {
        [System.Text.Json.Serialization.JsonPropertyName("tool")]
        public string Tool { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("arguments")]
        public Dictionary<string, object> Arguments { get; set; } = new();
    }
}
