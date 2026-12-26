namespace RagPipeline.Application.Models;

public class DocumentSearchResult
{
    public string DocumentName { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public string Content { get; set; } = string.Empty;

    public double Score { get; set; }
}