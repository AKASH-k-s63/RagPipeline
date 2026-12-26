using RagPipeline.Application.Models;

namespace RagPipeline.Application.Interfaces;

public interface IDocumentLoader
{
    Task<List<DocumentChunk>> LoadDocumentsAsync(
        string folderPath);
}