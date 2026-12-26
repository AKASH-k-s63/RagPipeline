using Microsoft.Extensions.Options;
using RagPipeline.Application.IService;
using System;
using System.Collections.Generic;
using System.Text;

namespace RagPipeline.Infrastructure.Ollama
{
    public class OllamaClient : ILLMService
    {
        private readonly HttpClient _httpClient;
        private readonly OllamaOptions _options;

        public OllamaClient(
            HttpClient httpClient,
            IOptions<OllamaOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<string> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            var request = new
            {
                model = _options.Model,
                prompt = prompt,
                stream = false
            };

            var response = await _httpClient.PostAsJsonAsync(
                "api/generate",
                request,
                cancellationToken);

            response.EnsureSuccessStatusCode();

            var result = await response.Content.ReadFromJsonAsync<OllamaResult>(
                cancellationToken: cancellationToken);

            return result?.Response ?? string.Empty;
        }

        private sealed class OllamaResult
        {
            public string Response { get; set; } = string.Empty;
        }
    }
}
