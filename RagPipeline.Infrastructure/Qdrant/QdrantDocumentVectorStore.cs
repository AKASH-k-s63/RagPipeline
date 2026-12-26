using Qdrant.Client;
using Qdrant.Client.Grpc;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.Models;

namespace RagPipeline.Infrastructure.Qdrant;

public class QdrantDocumentVectorStore : IDocumentVectorStore
{
    private readonly QdrantClient _client;

    private const string CollectionName = "knowledge_base";

    public QdrantDocumentVectorStore(QdrantClient client)
    {
        _client = client;
    }

    public async Task StoreAsync(
        List<DocumentChunk> chunks)
    {
        var points = chunks.Select(chunk =>
            new PointStruct
            {
                Id = Guid.NewGuid(),
                Vectors = chunk.Embedding,
                Payload =
                {
                    ["documentName"] = chunk.DocumentName,
                    ["chunkIndex"] = chunk.ChunkIndex,
                    ["content"] = chunk.Content
                }
            }).ToList();

        await _client.UpsertAsync(
            collectionName: CollectionName,
            points: points);
    }
}