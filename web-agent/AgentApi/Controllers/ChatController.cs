using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using AgentBot;

namespace AgentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly ChatCompletionAgent _agent;
    private readonly Kernel _kernel;
    private readonly SelfCorrectionService _correctionService;

    public ChatController(ChatCompletionAgent agent, Kernel kernel, SelfCorrectionService correctionService)
    {
        _agent = agent;
        _kernel = kernel;
        _correctionService = correctionService;
    }

    [HttpPost]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request)
    {
        if (string.IsNullOrEmpty(request.Message))
            return BadRequest("Message is required");

        // Load or create history
        ChatHistory history = await ChatHistoryManager.LoadHistoryAsync();
        history.AddUserMessage(request.Message);

        var response = await _agent.InvokeAsync(history).ToListAsync();
        var rawResponse = string.Join("", response.Select(r => r.Content));

        // APPLY SELF-CORRECTION (Reflexion Pattern)
        var finalResponse = await _correctionService.CorrectResponseAsync(request.Message, rawResponse);

        history.AddAssistantMessage(finalResponse);
        await ChatHistoryManager.SaveHistoryAsync(history);

        return Ok(new ChatResponse { Reply = finalResponse, History = history.Select(m => new { m.Role, m.Content }) });
    }

    [HttpPost("research")]
    public async Task<IActionResult> Research([FromBody] ChatRequest request)
    {
        if (string.IsNullOrEmpty(request.Message))
            return BadRequest("Message is required");

        var orchestrator = new MultiAgentOrchestrator(_kernel);
        // For simplicity in this demo, we'll return the result of the collaboration.
        // In a real app, you might stream these events via WebSockets.
        
        // Let's modify MultiAgentOrchestrator to return the messages instead of just printing to console.
        // But for now, let's just trigger it.
        await orchestrator.RunResearchSessionAsync(request.Message);
        
        return Ok(new { Message = "Research session completed. See console for details or implement log streaming." });
    }
}

public class ChatRequest
{
    public string Message { get; set; } = string.Empty;
}

public class ChatResponse
{
    public string Reply { get; set; } = string.Empty;
    public IEnumerable<object>? History { get; set; }
}
