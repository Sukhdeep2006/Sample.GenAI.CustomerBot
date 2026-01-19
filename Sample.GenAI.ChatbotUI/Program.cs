using Sample.GenAI.ChatbotUI.Components;
using Sample.GenAI.ChatbotUI.Configuration;
using Sample.GenAI.ChatbotUI.Services;
using Serilog;
using Serilog.Events;

// Configure Serilog
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("System", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File("logs/chatbot-.txt", 
        rollingInterval: RollingInterval.Day,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Use Serilog for logging
    builder.Host.UseSerilog();

    // Add services to the container
    builder.Services.AddRazorComponents()
        .AddInteractiveServerComponents();

    // Configure settings
    builder.Services.Configure<LLMSettings>(builder.Configuration.GetSection("LLM"));
    builder.Services.Configure<MCPServerSettings>(builder.Configuration.GetSection("MCPServer"));

    // Register HTTP clients
    builder.Services.AddHttpClient<MCPClientService>();

    // Register services
    builder.Services.AddScoped<AIService>();
    builder.Services.AddScoped<ChatService>();

    var app = builder.Build();

    // Configure the HTTP request pipeline
    if (!app.Environment.IsDevelopment())
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        app.UseHsts();
    }

    app.UseHttpsRedirection();

    app.UseStaticFiles();
    app.UseAntiforgery();

    app.MapRazorComponents<App>()
        .AddInteractiveServerRenderMode();

    var llmConfig = builder.Configuration.GetSection("LLM");
    var provider = llmConfig["Provider"] ?? "Ollama";
    var model = llmConfig["Model"] ?? "gemma2:4b";
    var endpoint = llmConfig["Endpoint"] ?? "http://localhost:11434";

    Log.Information("🤖 Customer Support Chatbot UI starting...");
    Log.Information("🔧 LLM Provider: {Provider}", provider);
    Log.Information("🔧 Model: {Model}", model);
    Log.Information("🔧 Endpoint: {Endpoint}", endpoint);
    Log.Information("🔧 Ensure MCP Server is running on: http://localhost:6001");
    Log.Information("🔧 Chatbot UI will be available at the URL shown below");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
