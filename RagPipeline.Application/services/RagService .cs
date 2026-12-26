using RagPipeline.Application.Interfaces;
using RagPipeline.Application.IService;
using RagPipeline.Application.Models;
using System.Text;

namespace RagPipeline.Application.Services;

public class RagService : IRagService
{
    private readonly IDocumentSearchService _searchService;
    private readonly ILLMService _llmService;

    public RagService(
        IDocumentSearchService searchService,
        ILLMService llmService)
    {
        _searchService = searchService;
        _llmService = llmService;
    }

    public async Task<RagResponse> GenerateAnswerAsync(string question)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        // 1. Retrieve relevant document chunks
        var searchResults = await _searchService.SearchAsync(question, 5);

        // 2. Build context from retrieved chunks
        var contextBuilder = new StringBuilder();

        foreach (var result in searchResults)
        {
            contextBuilder.AppendLine(
                $"Source: {result.DocumentName}, Chunk: {result.ChunkIndex}");

            contextBuilder.AppendLine(result.Content);
            contextBuilder.AppendLine();
        }

        // 3. Build the prompt
        var prompt = $"""
            You are a helpful AI assistant.

            Answer the question using only the provided context.

            If the answer is not available in the context,
            clearly say that you do not have enough information.

            CONTEXT:
            {contextBuilder}

            QUESTION:
            {question}

            ANSWER:
            """;

        // 4. Generate answer using the LLM
        var answer = await _llmService.GenerateAsync(prompt);

        // 5. Return answer and sources
        return new RagResponse
        {
            Question = question,
            Answer = answer,
            Sources = searchResults
        };
    }
}