using Microsoft.AspNetCore.Mvc;
using RagPipeline.Application.DTO;
//using RagPipeline.Application.DTOs;
//using RagPipeline.Application.Interfaces;
using RagPipeline.Application.IService;

namespace RagPipeline.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiController : ControllerBase
{
    private readonly ILLMService _llmService;

    public AiController(ILLMService llmService)
    {
        _llmService = llmService;
    }

    [HttpPost("generate")]
    public async Task<IActionResult> Generate(
        [FromBody] GenerateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
            return BadRequest("Prompt cannot be empty.");

        var result = await _llmService.GenerateAsync(
            request.Prompt,
            cancellationToken);

        return Ok(new GenerateResponse
        {
            Response = result
        });
    }
}