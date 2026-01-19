namespace Sample.GenAI.MCPServer.Models;

/// <summary>
/// Represents a request to execute an MCP tool.
/// </summary>
public class ToolExecutionRequest
{
    /// <summary>
    /// The name of the tool to execute.
    /// </summary>
    public string ToolName { get; set; } = string.Empty;

    /// <summary>
    /// Arguments to pass to the tool (key-value pairs).
    /// </summary>
    public Dictionary<string, object?> Arguments { get; set; } = new();
}

/// <summary>
/// Represents the result of a tool execution.
/// </summary>
public class ToolExecutionResponse
{
    /// <summary>
    /// Whether the tool execution was successful.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// The result data from the tool execution.
    /// </summary>
    public object? Data { get; set; }

    /// <summary>
    /// Error message if execution failed.
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// HTTP status code from the underlying API call.
    /// </summary>
    public int StatusCode { get; set; }

    /// <summary>
    /// The tool that was executed.
    /// </summary>
    public string ToolName { get; set; } = string.Empty;
}
