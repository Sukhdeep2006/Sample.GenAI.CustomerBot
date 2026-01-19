using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using Sample.GenAI.ChatbotUI.Configuration;

namespace Sample.GenAI.ChatbotUI.Services;

public class MCPClientService
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<MCPClientService> _logger;
    private readonly MCPServerSettings _settings;

    public MCPClientService(
        HttpClient httpClient,
        IOptions<MCPServerSettings> settings,
        ILogger<MCPClientService> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
        _settings = settings.Value;
        _httpClient.BaseAddress = new Uri(_settings.BaseUrl);
    }

    public async Task<List<MCPTool>> GetAvailableToolsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("/mcp/tools");
            response.EnsureSuccessStatusCode();
            
            var tools = await response.Content.ReadFromJsonAsync<List<MCPTool>>();
            return tools ?? new List<MCPTool>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching tools from MCP server");
            return new List<MCPTool>();
        }
    }

    public async Task<ToolExecutionResponse> ExecuteToolAsync(string toolName, Dictionary<string, object> arguments)
    {
        try
        {
            _logger.LogInformation("Executing tool: {ToolName} with arguments: {Arguments}", 
                toolName, JsonSerializer.Serialize(arguments));

            var request = new ToolExecutionRequest
            {
                ToolName = toolName,
                Arguments = arguments
            };

            var response = await _httpClient.PostAsJsonAsync("/mcp/execute", request);
            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<ToolExecutionResponse>();
            
            _logger.LogInformation("Tool execution completed: {ToolName}, Success: {Success}", 
                toolName, result?.Success);

            return result ?? new ToolExecutionResponse
            {
                Success = false,
                ErrorMessage = "Failed to parse response",
                ToolName = toolName
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool: {ToolName}", toolName);
            return new ToolExecutionResponse
            {
                Success = false,
                ErrorMessage = ex.Message,
                ToolName = toolName
            };
        }
    }
}

// MCP Models
public class MCPTool
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public ToolInputSchema? InputSchema { get; set; }
}

public class ToolInputSchema
{
    public string Type { get; set; } = "object";
    public Dictionary<string, ToolParameter>? Properties { get; set; }
    public List<string>? Required { get; set; }
}

public class ToolParameter
{
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class ToolExecutionRequest
{
    public string ToolName { get; set; } = string.Empty;
    public Dictionary<string, object> Arguments { get; set; } = new();
}

public class ToolExecutionResponse
{
    public bool Success { get; set; }
    public object? Data { get; set; }
    public string? ErrorMessage { get; set; }
    public int StatusCode { get; set; }
    public string ToolName { get; set; } = string.Empty;
}
