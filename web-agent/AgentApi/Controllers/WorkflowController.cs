using Microsoft.AspNetCore.Mvc;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgentApi.Controllers;

/// <summary>
/// Demonstrates Microsoft Agent Framework (MAF) style graph workflows.
/// MAF emphasizes structured, multi-step stateful workflows.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class WorkflowController : ControllerBase
{
    private readonly Kernel _kernel;

    public WorkflowController(Kernel kernel)
    {
        _kernel = kernel;
    }

    [HttpPost("execute")]
    public async Task<IActionResult> ExecuteWorkflow([FromBody] WorkflowRequest request)
    {
        // MAF Style: Defining a sequence of specialized agents (nodes in a graph)
        // Step 1: Analyst Agent
        ChatCompletionAgent analyst = new()
        {
            Name = "Analyst",
            Instructions = "Extract key requirements from the user input and output them as a bulleted list.",
            Kernel = _kernel
        };

        // Step 2: Architect Agent
        ChatCompletionAgent architect = new()
        {
            Name = "Architect",
            Instructions = "Based on the requirements, propose a high-level system architecture.",
            Kernel = _kernel
        };

        // Step 3: Developer Agent
        ChatCompletionAgent developer = new()
        {
            Name = "Developer",
            Instructions = "Provide a sample code implementation for the proposed architecture.",
            Kernel = _kernel
        };

        // In MAF, these would be nodes in a graph. Here we simulate the traversal.
        ChatHistory history = new();
        history.AddUserMessage(request.Goal);

        var steps = new List<object>();

        // Node 1: Analysis
        var analysis = await analyst.InvokeAsync(history).ToListAsync();
        var analysisText = string.Join("", analysis.Select(a => a.Content));
        steps.Add(new { Step = "Analysis", Result = analysisText });
        history.AddAssistantMessage(analysisText);

        // Node 2: Architecture
        var architecture = await architect.InvokeAsync(history).ToListAsync();
        var architectureText = string.Join("", architecture.Select(a => a.Content));
        steps.Add(new { Step = "Architecture", Result = architectureText });
        history.AddAssistantMessage(architectureText);

        // Node 3: Implementation
        var implementation = await developer.InvokeAsync(history).ToListAsync();
        var implementationText = string.Join("", implementation.Select(a => a.Content));
        steps.Add(new { Step = "Implementation", Result = implementationText });

        return Ok(new { 
            Goal = request.Goal,
            Steps = steps,
            Status = "Completed",
            Framework = "Microsoft Agent Framework (MAF) Graph Simulation"
        });
    }
}

public class WorkflowRequest
{
    public string Goal { get; set; } = string.Empty;
}
