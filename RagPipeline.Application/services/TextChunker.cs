
using RagPipeline.Application.Models;

namespace RagPipeline.Application.Services;

public class TextChunker
{
    public List<DocumentChunk> SplitText(
        string documentName,
        string text,
        int chunkSize = 500,
        int overlap = 100)
    {
        if (string.IsNullOrWhiteSpace(text))
            return [];

        if (chunkSize <= 0)
            throw new ArgumentException("Chunk size must be positive.");

        if (overlap < 0 || overlap >= chunkSize)
            throw new ArgumentException(
                "Overlap must be non-negative and smaller than chunk size.");

        var chunks = new List<DocumentChunk>();

        int startIndex = 0;
        int chunkIndex = 0;

        while (startIndex < text.Length)
        {
            int length = Math.Min(chunkSize, text.Length - startIndex);

            string content = text.Substring(startIndex, length);

            chunks.Add(new DocumentChunk
            {
                DocumentName = documentName,
                ChunkIndex = chunkIndex,
                Content = content
            });

            chunkIndex++;

            startIndex += chunkSize - overlap;
        }

        return chunks;
    }
}
