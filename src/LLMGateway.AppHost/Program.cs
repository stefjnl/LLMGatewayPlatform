var builder = DistributedApplication.CreateBuilder(args);

// Add PostgreSQL database
var postgres = builder.AddPostgres("postgres")
    .WithImage("postgres:16-alpine");

// Add database
var db = postgres.AddDatabase("llmgateway");

// Add the API project and reference the database
var api = builder.AddProject<Projects.LLMGateway_Api>("api")
    .WithReference(db);

builder.Build().Run();
