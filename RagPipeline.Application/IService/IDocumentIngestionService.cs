namespace RagPipeline.Application.Interfaces;

public interface IDocumentIngestionService
{
    Task<int> IngestAsync(string folderPath);
}