using RagPipeline.Application.Interfaces;
using RagPipeline.Application.Models;

namespace RagPipeline.Application.Services;

public class DocumentLoader : IDocumentLoader
{
    private readonly TextChunker _textChunker;

    public DocumentLoader(TextChunker textChunker)
    {
        _textChunker = textChunker;
    }

    public async Task<List<DocumentChunk>> LoadDocumentsAsync(
        string folderPath)
    {
        if (!Directory.Exists(folderPath))
            throw new DirectoryNotFoundException(
                $"Directory not found: {folderPath}");

        var allChunks = new List<DocumentChunk>();

        var files = Directory.GetFiles(
            folderPath, "*.txt", SearchOption.TopDirectoryOnly);

        foreach (var file in files)
        {
            string content = await File.ReadAllTextAsync(file);

            var chunks = _textChunker.SplitText(
                Path.GetFileName(file),
                content);

            allChunks.AddRange(chunks);
        }

        return allChunks;
    }
}