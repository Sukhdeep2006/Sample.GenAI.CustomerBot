namespace Sample.GenAI.MCPServer.Configuration;

/// <summary>
/// Configuration settings for the backend API connection.
/// </summary>
public class ApiSettings
{
    /// <summary>
    /// Base URL of the backend REST API (e.g., http://localhost:5001).
    /// Note: The /api prefix is included in the tool endpoint definitions.
    /// </summary>
    public string BaseUrl { get; set; } = "http://localhost:5001";

    /// <summary>
    /// Timeout in seconds for API requests.
    /// </summary>
    public int Timeout { get; set; } = 30;
}
