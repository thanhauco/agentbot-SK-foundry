using Microsoft.AspNetCore.Mvc;

namespace AgentBot.Controllers;

[ApiController]
[Route("api/collaboration")]
public class CollaborationController : ControllerBase
{
    private readonly CollaborationService _collaborationService;

    public CollaborationController(CollaborationService collaborationService)
    {
        _collaborationService = collaborationService;
    }

    [HttpPost("sprint")]
    public async Task<IActionResult> StartSprint([FromBody] CollaborationRequest request)
    {
        if (string.IsNullOrEmpty(request.Goal))
            return BadRequest("Goal is required");

        var result = await _collaborationService.OrchestrateDesignSprintAsync(request.Goal);
        return Ok(result);
    }
}

public class CollaborationRequest
{
    public string Goal { get; set; } = string.Empty;
}
