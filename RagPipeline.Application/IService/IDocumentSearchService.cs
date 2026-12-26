using RagPipeline.Application.Models;

namespace RagPipeline.Application.Interfaces;

public interface IDocumentSearchService
{
    Task<List<DocumentSearchResult>> SearchAsync( string query,int limit = 5);
}