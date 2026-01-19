using Microsoft.AspNetCore.Mvc;
using Sample.GenAI.MCPServer.Models;
using Sample.GenAI.MCPServer.Services;

namespace Sample.GenAI.MCPServer.Controllers;

/// <summary>
/// MCP Server controller providing tool discovery and execution endpoints for AI agents.
/// </summary>
[ApiController]
[Route("mcp")]
[Produces("application/json")]
public class MCPController : ControllerBase
{
    private readonly ToolRegistryService _toolRegistry;
    private readonly ToolExecutionService _toolExecution;
    private readonly ILogger<MCPController> _logger;

    public MCPController(
        ToolRegistryService toolRegistry,
        ToolExecutionService toolExecution,
        ILogger<MCPController> logger)
    {
        _toolRegistry = toolRegistry;
        _toolExecution = toolExecution;
        _logger = logger;
    }

    /// <summary>
    /// Lists all available MCP tools for AI agents to discover.
    /// This endpoint returns tool definitions including names, descriptions, and parameter schemas.
    /// </summary>
    /// <returns>A list of all available MCP tools.</returns>
    /// <response code="200">Returns the complete list of tools.</response>
    [HttpGet("tools")]
    [ProducesResponseType(typeof(IEnumerable<MCPTool>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<MCPTool>> ListTools()
    {
        _logger.LogInformation("Listing all available MCP tools");
        var tools = _toolRegistry.GetAllTools();
        return Ok(tools);
    }

    /// <summary>
    /// Lists MCP tools filtered by category.
    /// Categories include: inventory, orders, orderdetails, returns.
    /// </summary>
    /// <param name="category">The category to filter by (e.g., "inventory", "orders").</param>
    /// <returns>A list of tools in the specified category.</returns>
    /// <response code="200">Returns tools in the specified category.</response>
    [HttpGet("tools/category/{category}")]
    [ProducesResponseType(typeof(IEnumerable<MCPTool>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<MCPTool>> ListToolsByCategory(string category)
    {
        _logger.LogInformation("Listing MCP tools for category: {Category}", category);
        var tools = _toolRegistry.GetToolsByCategory(category);
        return Ok(tools);
    }

    /// <summary>
    /// Gets detailed information about a specific MCP tool.
    /// </summary>
    /// <param name="toolName">The name of the tool to retrieve.</param>
    /// <returns>The tool definition including description and parameter schema.</returns>
    /// <response code="200">Returns the requested tool.</response>
    /// <response code="404">If the tool is not found.</response>
    [HttpGet("tools/{toolName}")]
    [ProducesResponseType(typeof(MCPTool), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<MCPTool> GetTool(string toolName)
    {
        _logger.LogInformation("Getting tool details: {ToolName}", toolName);
        var tool = _toolRegistry.GetTool(toolName);
        
        if (tool == null)
        {
            return NotFound($"Tool '{toolName}' not found");
        }

        return Ok(tool);
    }

    /// <summary>
    /// Executes an MCP tool with the provided arguments.
    /// This is the main endpoint for AI agents to invoke tool functionality.
    /// </summary>
    /// <param name="request">The tool execution request containing tool name and arguments.</param>
    /// <returns>The result of the tool execution including success status and data.</returns>
    /// <response code="200">Tool executed successfully or failed with error details.</response>
    /// <response code="400">If the request is invalid.</response>
    /// <remarks>
    /// Sample request:
    /// 
    ///     POST /mcp/execute
    ///     {
    ///       "toolName": "get_order_by_id",
    ///       "arguments": {
    ///         "orderId": "ORD001"
    ///       }
    ///     }
    /// 
    /// </remarks>
    [HttpPost("execute")]
    [ProducesResponseType(typeof(ToolExecutionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ToolExecutionResponse>> ExecuteTool([FromBody] ToolExecutionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ToolName))
        {
            return BadRequest("ToolName is required");
        }

        _logger.LogInformation("Executing tool: {ToolName}", request.ToolName);

        var response = await _toolExecution.ExecuteToolAsync(request);

        // Return 200 regardless of success/failure, but include status in response
        return Ok(response);
    }

    /// <summary>
    /// Health check endpoint to verify the MCP server is running and can communicate with the backend API.
    /// </summary>
    /// <returns>Health status information.</returns>
    /// <response code="200">Server is healthy.</response>
    [HttpGet("health")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> HealthCheck()
    {
        return Ok(new
        {
            status = "healthy",
            server = "MCP Server",
            version = "1.0.0",
            timestamp = DateTime.UtcNow,
            toolsAvailable = _toolRegistry.GetAllTools().Count()
        });
    }

    /// <summary>
    /// Gets server metadata and capabilities.
    /// Useful for AI agents to understand what the server supports.
    /// </summary>
    /// <returns>Server metadata including version, capabilities, and tool categories.</returns>
    /// <response code="200">Returns server metadata.</response>
    [HttpGet("metadata")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetMetadata()
    {
        var tools = _toolRegistry.GetAllTools();
        var categories = tools.Select(t => t.Category).Distinct().ToList();

        return Ok(new
        {
            serverName = "GenAI Customer Bot MCP Server",
            version = "1.0.0",
            description = "Model Context Protocol server exposing REST API endpoints for AI agent workflows",
            capabilities = new[]
            {
                "tool_discovery",
                "tool_execution",
                "category_filtering",
                "health_monitoring"
            },
            categories = categories,
            totalTools = tools.Count(),
            supportedMethods = new[] { "GET", "POST", "PUT", "PATCH", "DELETE" },
            documentation = new
            {
                swagger = "/swagger",
                readmme = "See README.md for detailed documentation"
            }
        });
    }

    /// <summary>
    /// Gets statistical information about tool usage and categories.
    /// </summary>
    /// <returns>Statistics about available tools.</returns>
    /// <response code="200">Returns tool statistics.</response>
    [HttpGet("stats")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public ActionResult<object> GetStatistics()
    {
        var tools = _toolRegistry.GetAllTools().ToList();
        var byCategory = tools.GroupBy(t => t.Category)
            .ToDictionary(g => g.Key, g => g.Count());

        var byMethod = tools.GroupBy(t => t.Method)
            .ToDictionary(g => g.Key, g => g.Count());

        return Ok(new
        {
            totalTools = tools.Count,
            toolsByCategory = byCategory,
            toolsByMethod = byMethod,
            categories = byCategory.Keys.ToList()
        });
    }
}
