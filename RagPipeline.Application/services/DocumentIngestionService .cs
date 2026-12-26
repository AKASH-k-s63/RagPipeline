using RagPipeline.Application.Interfaces;

namespace RagPipeline.Application.Services;

public class DocumentIngestionService : IDocumentIngestionService
{
    private readonly IDocumentEmbeddingService _embeddingService;
    private readonly IDocumentVectorStore _vectorStore;

    public DocumentIngestionService(
        IDocumentEmbeddingService embeddingService,
        IDocumentVectorStore vectorStore)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task<int> IngestAsync(string folderPath)
    {
        // Generate embeddings
        var embeddedChunks =
            await _embeddingService.GenerateEmbeddingsAsync(folderPath);

        // Store embeddings in Qdrant
        await _vectorStore.StoreAsync(embeddedChunks);

        return embeddedChunks.Count;
    }
}