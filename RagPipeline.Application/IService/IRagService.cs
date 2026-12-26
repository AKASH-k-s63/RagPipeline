using RagPipeline.Application.Models;

namespace RagPipeline.Application.Interfaces;

public interface IRagService
{
    Task<RagResponse> GenerateAnswerAsync(string question);
}