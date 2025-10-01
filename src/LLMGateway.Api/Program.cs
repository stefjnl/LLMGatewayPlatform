using LLMGateway.Api.Middleware;
using LLMGateway.Application;
using LLMGateway.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add Clean Architecture layers
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Configure API Key authentication
builder.Services.Configure<ApiKeyAuthOptions>(
    builder.Configuration.GetSection(ApiKeyAuthOptions.SectionName));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Add global exception handling middleware
app.UseGlobalExceptionHandling();

// Add API Key authentication middleware
app.UseApiKeyAuth();

app.UseAuthorization();
app.MapControllers();

app.Run();
