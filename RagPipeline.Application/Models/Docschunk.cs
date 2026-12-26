namespace RagPipeline.Application.Models;

public class DocumentChunk
{
    public string DocumentName { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public string Content { get; set; } = string.Empty;
    public float[] Embedding { get; set; } = [];
}