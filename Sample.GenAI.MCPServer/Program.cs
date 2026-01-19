using System.Reflection;
using Sample.GenAI.MCPServer.Configuration;
using Sample.GenAI.MCPServer.Services;

var builder = WebApplication.CreateBuilder(args);

// Configure API settings
builder.Services.Configure<ApiSettings>(builder.Configuration.GetSection("ApiSettings"));

// Register services
builder.Services.AddSingleton<ToolRegistryService>();
builder.Services.AddHttpClient<ToolExecutionService>();

// Add controllers
builder.Services.AddControllers();

// Configure Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Version = "v1",
        Title = "GenAI Customer Bot MCP Server",
        Description = "Model Context Protocol (MCP) server exposing REST API endpoints as tools for AI agent workflows. " +
                      "This server provides tool discovery, execution, and management capabilities for Agentic AI applications.",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "API Support"
        }
    });

    // Include XML comments
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }
});

// Add CORS for AI agent access
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAIAgents", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "MCP Server v1");
        options.DocumentTitle = "MCP Server Documentation";
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAIAgents");

app.UseAuthorization();

app.MapControllers();

// Log startup information
app.Logger.LogInformation("MCP Server starting...");
app.Logger.LogInformation("Swagger UI available at: /swagger");
app.Logger.LogInformation("Tool discovery endpoint: /mcp/tools");
app.Logger.LogInformation("Tool execution endpoint: /mcp/execute");

app.Run();
