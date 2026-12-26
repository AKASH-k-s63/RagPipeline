using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.Models;

namespace RagPipeline.Infrastructure.Qdrant;

public class QdrantDocumentSearchService : IDocumentSearchService
{
    private readonly QdrantClient _client;
    private readonly IEmbeddingService _embeddingService;

    private const string CollectionName = "knowledge_base";

    public QdrantDocumentSearchService(
        QdrantClient client,
        IEmbeddingService embeddingService)
    {
        _client = client;
        _embeddingService = embeddingService;
    }

    public async Task<List<DocumentSearchResult>> SearchAsync(
        string query,
        int limit = 5)
    {
        if (string.IsNullOrWhiteSpace(query))
            throw new ArgumentException("Search query cannot be empty.");

        if (limit <= 0)
            throw new ArgumentException("Limit must be greater than zero.");

        // Step 1: Convert user question into an embedding
        var queryVector =
            await _embeddingService.GenerateEmbeddingAsync(query);

        // Step 2: Search Qdrant
        var results = await _client.SearchAsync(
            collectionName: CollectionName,
            vector: queryVector,
            limit: (ulong)limit);

        // Step 3: Convert Qdrant results into application models
        return results.Select(point => new DocumentSearchResult
        {
            DocumentName = point.Payload["documentName"].StringValue,
            ChunkIndex = (int)point.Payload["chunkIndex"].IntegerValue,
            Content = point.Payload["content"].StringValue,
            Score = point.Score
        }).ToList();
    }
}