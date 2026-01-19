namespace Sample.GenAI.ChatbotUI.Configuration;

public class LLMSettings
{
    public string Provider { get; set; } = "OpenAI";
    public string Model { get; set; } = "gpt-4o-mini";
    public string Endpoint { get; set; } = string.Empty;
    public string ApiKey { get; set; } = string.Empty;
}

public class MCPServerSettings
{
    public string BaseUrl { get; set; } = "http://localhost:6001";
}
