using Microsoft.AspNetCore.Mvc;
using RagPipeline.Application.Interfaces;
using RagPipeline.Application.Models;

namespace RagPipeline.Api.Controllers;

[ApiController]
[Route("api/ai")]
public class AiRagController : ControllerBase
{
    private readonly IRagService _ragService;

    public AiRagController(IRagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost("ask")]
    public async Task<IActionResult> Ask(
        [FromBody] DocumentSearchRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
            return BadRequest("Question cannot be empty.");

        var result = await _ragService.GenerateAnswerAsync(
            request.Query);

        return Ok(result);
    }
}