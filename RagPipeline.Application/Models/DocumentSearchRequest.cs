namespace RagPipeline.Application.Models;

public class DocumentSearchRequest
{
    public string Query { get; set; } = string.Empty;

    public int Limit { get; set; } = 5;
}