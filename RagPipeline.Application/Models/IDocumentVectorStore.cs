using RagPipeline.Application.Models;

namespace RagPipeline.Application.Interfaces;

public interface IDocumentVectorStore
{
    Task StoreAsync(List<DocumentChunk> chunks);
}