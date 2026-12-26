namespace RagPipeline.Application.Models;

public class RagResponse
{
    public string Question { get; set; } = string.Empty;

    public string Answer { get; set; } = string.Empty;

    public List<DocumentSearchResult> Sources { get; set; } = [];
}