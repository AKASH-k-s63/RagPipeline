using System.Text.Json.Serialization;

namespace RagPipeline.Application.Models;

public class EmbeddingResponse
{
    [JsonPropertyName("embeddings")]
    public List<float[]> Embeddings { get; set; } = [];
}