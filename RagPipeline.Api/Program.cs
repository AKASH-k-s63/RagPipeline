using Microsoft.Extensions.Options;
using Qdrant.Client;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.IService;
using RagPipeline.Application.Services;
using RagPipeline.Infrastructure.Ollama;
using RagPipeline.Infrastructure.Qdrant;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// =====================================================
// 1. API CONFIGURATION
// =====================================================

builder.Services.AddControllers();
builder.Services.AddOpenApi();


// =====================================================
// 2. APPLICATION SERVICES
// =====================================================

// Document Processing
builder.Services.AddSingleton<TextChunker>();

builder.Services.AddScoped<IDocumentLoader, DocumentLoader>();

builder.Services.AddScoped<IDocumentEmbeddingService,DocumentEmbeddingService>();

builder.Services.AddScoped<IDocumentIngestionService,DocumentIngestionService>();


// =====================================================
// 3. OLLAMA CONFIGURATION
// =====================================================

builder.Services.Configure<OllamaOptions>(
    builder.Configuration.GetSection("Ollama"));


// LLM Service
builder.Services.AddHttpClient<ILLMService, OllamaClient>(
    (serviceProvider, httpClient) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<OllamaOptions>>()
            .Value;

        httpClient.BaseAddress = new Uri(options.BaseUrl);
        httpClient.Timeout = TimeSpan.FromMinutes(3);
    });


// Embedding Service
builder.Services.AddHttpClient<IEmbeddingService,
    OllamaEmbeddingService>(
    (serviceProvider, httpClient) =>
    {
        var options = serviceProvider
            .GetRequiredService<IOptions<OllamaOptions>>()
            .Value;

        httpClient.BaseAddress = new Uri(options.BaseUrl);
        httpClient.Timeout = TimeSpan.FromMinutes(3);
    });


// =====================================================
// 4. QDRANT CONFIGURATION
// =====================================================

// Qdrant Client
builder.Services.AddSingleton<QdrantClient>(_ =>
    new QdrantClient(
        host: "rag-qdrant",
        port: 6334,
        https: false));


// Vector Store
builder.Services.AddScoped<IDocumentVectorStore,QdrantDocumentVectorStore>();


// Document Search
builder.Services.AddScoped<IDocumentSearchService,QdrantDocumentSearchService>();

//Rag 
builder.Services.AddScoped<IRagService, RagService>();

// =====================================================
// 5. BUILD APPLICATION
// =====================================================

var app = builder.Build();


// =====================================================
// 6. MIDDLEWARE CONFIGURATION
// =====================================================

// OpenAPI + Scalar
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


// =====================================================
// 7. ENDPOINT CONFIGURATION
// =====================================================

app.MapControllers();

app.Run();