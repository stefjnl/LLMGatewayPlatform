using LLMGateway.Api.Extensions;
using LLMGateway.Api.Middleware;
using LLMGateway.Application;
using LLMGateway.Infrastructure;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Serilog configuration
Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();

builder.Host.UseSerilog();

// Service registration
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// API Key authentication options
builder.Services.Configure<ApiKeyAuthOptions>(builder.Configuration.GetSection(ApiKeyAuthOptions.SectionName));

// API services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// Add Swagger with API key authentication
builder.Services.AddSwaggerWithApiKey();

var app = builder.Build();

// Middleware pipeline
app.UseSerilogRequestLogging();

// Configure Swagger UI
app.UseSwaggerWithApiKey();

app.UseMiddleware<ApiKeyAuthMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();

// Make Program accessible to tests
public partial class Program { }