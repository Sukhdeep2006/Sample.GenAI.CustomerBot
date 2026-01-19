namespace Sample.GenAI.MCPServer.Models;

/// <summary>
/// Represents an MCP tool definition that can be consumed by AI agents.
/// </summary>
public class MCPTool
{
    /// <summary>
    /// Unique identifier for the tool.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable description of what the tool does.
    /// </summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// JSON schema defining the input parameters for this tool.
    /// </summary>
    public ToolInputSchema InputSchema { get; set; } = new();

    /// <summary>
    /// HTTP method to use when calling the underlying API.
    /// </summary>
    public string Method { get; set; } = "GET";

    /// <summary>
    /// The API endpoint URL template.
    /// </summary>
    public string Endpoint { get; set; } = string.Empty;

    /// <summary>
    /// Category/domain this tool belongs to (e.g., "inventory", "orders").
    /// </summary>
    public string Category { get; set; } = string.Empty;
}

/// <summary>
/// JSON Schema definition for tool input parameters.
/// </summary>
public class ToolInputSchema
{
    public string Type { get; set; } = "object";
    public Dictionary<string, ToolParameter> Properties { get; set; } = new();
    public List<string> Required { get; set; } = new();
}

/// <summary>
/// Represents a single parameter in the tool input schema.
/// </summary>
public class ToolParameter
{
    public string Type { get; set; } = "string";
    public string Description { get; set; } = string.Empty;
    public object? Default { get; set; }
    public List<string>? Enum { get; set; }
}
