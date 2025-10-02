using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using LLMGateway.Infrastructure.Persistence;
using LLMGateway.Application.Interfaces;
using LLMGateway.Infrastructure.Providers;

namespace LLMGateway.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.ConfigureAppConfiguration((context, config) =>
        {
            // Add test configuration
            var testConfig = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string>
                {
                    ["ConnectionStrings:DefaultConnection"] = "InMemoryTestDb",
                    ["Authentication:ApiKey"] = "dev-test-key-12345",
                    ["NanoGPT:BaseUrl"] = "https://api.nanogpt.com/v1",
                    ["NanoGPT:ApiKey"] = "test-nanogpt-key",
                    ["NanoGPT:TimeoutSeconds"] = "30"
                })
                .Build();
            
            config.AddConfiguration(testConfig);
        });

        builder.ConfigureServices(services =>
        {
            // Remove the existing DbContext registration
            var descriptor = services.SingleOrDefault(
                d => d.ServiceType == typeof(DbContextOptions<GatewayDbContext>));
            
            if (descriptor != null)
            {
                services.Remove(descriptor);
            }

            // Add in-memory database
            services.AddDbContext<GatewayDbContext>(options =>
            {
                options.UseInMemoryDatabase("TestDb");
            });

            // Replace the real ILLMProvider with a mock implementation for testing
            var llmProviderDescriptor = services.SingleOrDefault(s => s.ServiceType == typeof(ILLMProvider));
            if (llmProviderDescriptor != null)
            {
                services.Remove(llmProviderDescriptor);
            }

            // Add a mock ILLMProvider service
            services.AddScoped<ILLMProvider, MockNanoGPTClient>();

            // Create the database
            var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<GatewayDbContext>();
            context.Database.EnsureCreated();
        });
    }
}