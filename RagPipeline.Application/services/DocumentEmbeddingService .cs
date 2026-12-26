using RagPipeline.Application.Interfaces;
using RagPipeline.Application.IService;
using RagPipeline.Application.Models;

namespace RagPipeline.Application.Services;

public class DocumentEmbeddingService : IDocumentEmbeddingService
{
    private readonly IDocumentLoader _documentLoader;
    private readonly IEmbeddingService _embeddingService;

    public DocumentEmbeddingService(
        IDocumentLoader documentLoader,
        IEmbeddingService embeddingService)
    {
        _documentLoader = documentLoader;
        _embeddingService = embeddingService;
    }

    public async Task<List<DocumentChunk>> GenerateEmbeddingsAsync(
        string folderPath)
    {
        var chunks = await _documentLoader.LoadDocumentsAsync(folderPath);

        var embeddedChunks = new List<DocumentChunk>();

        foreach (var chunk in chunks)
        {
            var vector = await _embeddingService.GenerateEmbeddingAsync(
                chunk.Content);

            embeddedChunks.Add(new DocumentChunk
            {
                DocumentName = chunk.DocumentName,
                ChunkIndex = chunk.ChunkIndex,
                Content = chunk.Content,
                Embedding = vector
            });
        }

        return embeddedChunks;
    }
}