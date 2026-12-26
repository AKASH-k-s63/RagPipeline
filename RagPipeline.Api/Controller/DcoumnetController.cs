using Microsoft.AspNetCore.Mvc;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.IService;
using RagPipeline.Application.Models;

namespace RagPipeline.Api.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentController : ControllerBase
{
    private readonly IDocumentLoader _documentLoader;
    private readonly IEmbeddingService _embeddingService;
    private readonly IDocumentEmbeddingService _documentEmbeddingService;
    private readonly IDocumentIngestionService _ingestionService;
    private readonly IDocumentSearchService _searchService;
    public DocumentController(
     IDocumentLoader documentLoader,
     IEmbeddingService embeddingService,
     IDocumentEmbeddingService documentEmbeddingService,
     IDocumentIngestionService ingestionService,
     IDocumentSearchService searchService)
    {
        _documentLoader = documentLoader;
        _embeddingService = embeddingService;
        _documentEmbeddingService = documentEmbeddingService;
        _ingestionService = ingestionService;
        _searchService = searchService;
    }

    [HttpPost("ingest")]
    public async Task<IActionResult> IngestDocuments()
    {
        var folderPath = Path.GetFullPath(
      Path.Combine(
          Directory.GetCurrentDirectory(),
          "..",
          "Documents",
          "KnowledgeBase"));

        var chunks = await _documentLoader.LoadDocumentsAsync(folderPath);

        return Ok(new
        {
            TotalChunks = chunks.Count,
            Documents = chunks
                .GroupBy(x => x.DocumentName)
                .Select(x => new
                {
                    DocumentName = x.Key,
                    ChunkCount = x.Count()
                }),
            SampleChunks = chunks.Take(3)
        });
    }

    [HttpPost("test-embedding")]
    public async Task<IActionResult> TestEmbedding(
    [FromBody] string text)
    {
        var embedding =
            await _embeddingService.GenerateEmbeddingAsync(text);

        return Ok(new
        {
            InputText = text,
            VectorDimensions = embedding.Length,
            SampleVector = embedding.Take(10)
        });
    }

    [HttpPost("generate-embeddings")]
    public async Task<IActionResult> GenerateEmbeddings()
    {
        var folderPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Documents",
            "KnowledgeBase");

        var embeddedChunks =
            await _documentEmbeddingService.GenerateEmbeddingsAsync(folderPath);

        return Ok(new
        {
            TotalChunks = embeddedChunks.Count,
            TotalVectors = embeddedChunks.Count,
            VectorDimensions = embeddedChunks.FirstOrDefault()?.Embedding.Length ?? 0,
            Sample = embeddedChunks.Take(2).Select(x => new
            {
                x.DocumentName,
                x.ChunkIndex,
                x.Content,
                EmbeddingSample = x.Embedding.Take(5)
            })
        });
    }
    [HttpPost("ingest-to-vector-store")]
    public async Task<IActionResult> IngestToVectorStore()
    {
        var folderPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "Documents",
            "KnowledgeBase");

        var totalStored = await _ingestionService.IngestAsync(folderPath);

        return Ok(new
        {
            Message = "Documents successfully ingested into Qdrant.",
            TotalVectorsStored = totalStored,
            CollectionName = "knowledge_base"
        });
    }
    [HttpPost("search")]
    public async Task<IActionResult> Search(
    [FromBody] DocumentSearchRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return BadRequest("Query cannot be empty.");

        if (request.Limit <= 0 || request.Limit > 20)
            return BadRequest("Limit must be between 1 and 20.");

        var results = await _searchService.SearchAsync(
            request.Query,
            request.Limit);

        return Ok(new
        {
            Query = request.Query,
            TotalResults = results.Count,
            Results = results
        });
    }
}