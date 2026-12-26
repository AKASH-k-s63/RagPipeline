using System;
using System.Collections.Generic;
using System.Text;

namespace RagPipeline.Infrastructure.Ollama;

public class OllamaOptions
{
    public string BaseUrl { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string EmbeddingModel { get; set; } = string.Empty;
}