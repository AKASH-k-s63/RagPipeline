
using System.Net.Http.Json;
using Microsoft.Extensions.Options;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.Models;

namespace RagPipeline.Infrastructure.Ollama;

public class OllamaEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly OllamaOptions _options;

    public OllamaEmbeddingService(
        HttpClient httpClient,
        IOptions<OllamaOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<float[]> GenerateEmbeddingAsync(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            throw new ArgumentException("Text cannot be empty.");

        var request = new
        {
            model = _options.EmbeddingModel,
            input = text
        };

        var response = await _httpClient.PostAsJsonAsync(
            "api/embed",
            request);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<EmbeddingResponse>();

        var embedding = result?.Embeddings.FirstOrDefault();

        if (embedding is null || embedding.Length == 0)
            throw new InvalidOperationException(
                "Ollama returned an empty embedding.");

        return embedding;
    }
}
