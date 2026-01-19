using System.Text;
using System.Text.Json;
using Sample.GenAI.MCPServer.Configuration;
using Sample.GenAI.MCPServer.Models;
using Microsoft.Extensions.Options;

namespace Sample.GenAI.MCPServer.Services;

/// <summary>
/// Service responsible for executing MCP tools by making HTTP calls to the backend API.
/// </summary>
public class ToolExecutionService
{
    private readonly HttpClient _httpClient;
    private readonly ToolRegistryService _toolRegistry;
    private readonly ApiSettings _apiSettings;
    private readonly ILogger<ToolExecutionService> _logger;

    public ToolExecutionService(
        HttpClient httpClient,
        ToolRegistryService toolRegistry,
        IOptions<ApiSettings> apiSettings,
        ILogger<ToolExecutionService> logger)
    {
        _httpClient = httpClient;
        _toolRegistry = toolRegistry;
        _apiSettings = apiSettings.Value;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(_apiSettings.BaseUrl);
        _httpClient.Timeout = TimeSpan.FromSeconds(_apiSettings.Timeout);
    }

    /// <summary>
    /// Executes a tool with the provided arguments.
    /// </summary>
    public async Task<ToolExecutionResponse> ExecuteToolAsync(ToolExecutionRequest request)
    {
        try
        {
            var tool = _toolRegistry.GetTool(request.ToolName);
            if (tool == null)
            {
                return new ToolExecutionResponse
                {
                    Success = false,
                    ErrorMessage = $"Tool '{request.ToolName}' not found",
                    StatusCode = 404,
                    ToolName = request.ToolName
                };
            }

            _logger.LogInformation("Executing tool: {ToolName} with arguments: {Arguments}", 
                request.ToolName, JsonSerializer.Serialize(request.Arguments));

            // Build the endpoint URL with path parameters
            var endpoint = BuildEndpointUrl(tool, request.Arguments);

            HttpResponseMessage? response = null;

            switch (tool.Method.ToUpper())
            {
                case "GET":
                    // Add query parameters for GET requests
                    var urlWithQuery = BuildUrlWithQueryParameters(endpoint, request.Arguments, tool);
                    response = await _httpClient.GetAsync(urlWithQuery);
                    break;

                case "POST":
                    var postBody = PrepareRequestBody(request.Arguments, tool);
                    var postContent = new StringContent(postBody, Encoding.UTF8, "application/json");
                    response = await _httpClient.PostAsync(endpoint, postContent);
                    break;

                case "PUT":
                    var putBody = PrepareRequestBody(request.Arguments, tool);
                    var putContent = new StringContent(putBody, Encoding.UTF8, "application/json");
                    response = await _httpClient.PutAsync(endpoint, putContent);
                    break;

                case "PATCH":
                    var patchBody = PrepareRequestBody(request.Arguments, tool);
                    var patchContent = new StringContent(patchBody, Encoding.UTF8, "application/json");
                    response = await _httpClient.PatchAsync(endpoint, patchContent);
                    break;

                case "DELETE":
                    response = await _httpClient.DeleteAsync(endpoint);
                    break;

                default:
                    return new ToolExecutionResponse
                    {
                        Success = false,
                        ErrorMessage = $"Unsupported HTTP method: {tool.Method}",
                        StatusCode = 400,
                        ToolName = request.ToolName
                    };
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            
            _logger.LogInformation("Tool execution completed: {ToolName}, StatusCode: {StatusCode}", 
                request.ToolName, (int)response.StatusCode);

            if (response.IsSuccessStatusCode)
            {
                object? data = null;
                if (!string.IsNullOrWhiteSpace(responseContent))
                {
                    try
                    {
                        data = JsonSerializer.Deserialize<object>(responseContent);
                    }
                    catch
                    {
                        data = responseContent;
                    }
                }

                return new ToolExecutionResponse
                {
                    Success = true,
                    Data = data,
                    StatusCode = (int)response.StatusCode,
                    ToolName = request.ToolName
                };
            }
            else
            {
                return new ToolExecutionResponse
                {
                    Success = false,
                    ErrorMessage = responseContent,
                    StatusCode = (int)response.StatusCode,
                    ToolName = request.ToolName
                };
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool: {ToolName}", request.ToolName);
            return new ToolExecutionResponse
            {
                Success = false,
                ErrorMessage = $"Exception: {ex.Message}",
                StatusCode = 500,
                ToolName = request.ToolName
            };
        }
    }

    /// <summary>
    /// Builds the endpoint URL by replacing path parameters with actual values.
    /// </summary>
    private string BuildEndpointUrl(MCPTool tool, Dictionary<string, object?> arguments)
    {
        var endpoint = tool.Endpoint;

        // Replace path parameters (e.g., {productSKU} with actual value)
        foreach (var arg in arguments)
        {
            var placeholder = $"{{{arg.Key}}}";
            if (endpoint.Contains(placeholder, StringComparison.OrdinalIgnoreCase))
            {
                endpoint = endpoint.Replace(placeholder, arg.Value?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
            }
        }

        return endpoint;
    }

    /// <summary>
    /// Builds URL with query parameters for GET requests.
    /// </summary>
    private string BuildUrlWithQueryParameters(string baseUrl, Dictionary<string, object?> arguments, MCPTool tool)
    {
        var queryParams = new List<string>();

        foreach (var arg in arguments)
        {
            // Skip if it's a path parameter (already in URL)
            if (tool.Endpoint.Contains($"{{{arg.Key}}}", StringComparison.OrdinalIgnoreCase))
                continue;

            // Add as query parameter
            if (arg.Value != null)
            {
                queryParams.Add($"{arg.Key}={Uri.EscapeDataString(arg.Value.ToString() ?? string.Empty)}");
            }
        }

        if (queryParams.Any())
        {
            return $"{baseUrl}?{string.Join("&", queryParams)}";
        }

        return baseUrl;
    }

    /// <summary>
    /// Prepares the request body for POST, PUT, and PATCH requests.
    /// </summary>
    private string PrepareRequestBody(Dictionary<string, object?> arguments, MCPTool tool)
    {
        // For PATCH requests with single value (like updating status), send just the value
        if (tool.Method.ToUpper() == "PATCH" && arguments.Count == 2) // One path param + one body param
        {
            // Find the non-path parameter
            foreach (var arg in arguments)
            {
                if (!tool.Endpoint.Contains($"{{{arg.Key}}}", StringComparison.OrdinalIgnoreCase))
                {
                    return JsonSerializer.Serialize(arg.Value);
                }
            }
        }

        // For other requests, send the full object
        var bodyArgs = arguments.Where(a => 
            !tool.Endpoint.Contains($"{{{a.Key}}}", StringComparison.OrdinalIgnoreCase))
            .ToDictionary(a => a.Key, a => a.Value);

        return JsonSerializer.Serialize(bodyArgs);
    }
}
