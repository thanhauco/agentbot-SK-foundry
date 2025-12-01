using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Agents.Chat;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgentBot;

public class CollaborationMessage
{
    public string AgentName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}

public class CollaborationResult
{
    public string FinalOutput { get; set; } = string.Empty;
    public List<CollaborationMessage> Transcript { get; set; } = new();
}

public class CollaborationService
{
    private readonly Kernel _kernel;

    public CollaborationService(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task<CollaborationResult> OrchestrateDesignSprintAsync(string projectGoal)
    {
        var result = new CollaborationResult();

        // 1. Specialist Agents
        ChatCompletionAgent architect = new()
        {
            Name = "SystemArchitect",
            Instructions = "You are a Senior System Architect. Define the technical stack, infrastructure, and core logic components for the project. Be technical and precise.",
            Kernel = _kernel
        };

        ChatCompletionAgent designer = new()
        {
            Name = "UIDesigner",
            Instructions = "You are a Creative UI/UX Designer. Define the visual style, user experience flow, and design language (e.g., Glassmorphism, Material). Focus on aesthetics.",
            Kernel = _kernel
        };

        ChatCompletionAgent productOwner = new()
        {
            Name = "ProductOwner",
            Instructions = "You are the Product Owner. Review the architecture and design. Ensure they align with the business goal. If both are solid, say 'READY FOR LAUNCH'. Otherwise, provide feedback.",
            Kernel = _kernel
        };

        // 2. Orchestration Strategy
        var chat = new AgentGroupChat(architect, designer, productOwner)
        {
            ExecutionSettings = new()
            {
                TerminationStrategy = new LaunchTerminationStrategy()
                {
                    Agents = [productOwner],
                    MaximumIterations = 8
                }
            }
        };

        // 3. Start Session
        chat.AddChatMessage(new ChatMessageContent(AuthorRole.User, projectGoal));

        await foreach (var content in chat.InvokeAsync())
        {
            result.Transcript.Add(new CollaborationMessage 
            { 
                AgentName = content.AuthorName ?? "Unknown", 
                Message = content.Content ?? "",
                Role = content.Role.ToString()
            });

            if (content.Content?.Contains("READY FOR LAUNCH", StringComparison.OrdinalIgnoreCase) == true)
            {
                result.FinalOutput = "Collaboration Successful: Product roadmap and design system finalized.";
            }
        }

        if (string.IsNullOrEmpty(result.FinalOutput))
        {
            result.FinalOutput = "Collaboration reached maximum iterations. Review the partial roadmap below.";
        }

        return result;
    }

    private class LaunchTerminationStrategy : TerminationStrategy
    {
        protected override Task<bool> ShouldAgentTerminateAsync(Agent agent, IReadOnlyList<ChatMessageContent> history, CancellationToken cancellationToken)
        {
            return Task.FromResult(history.LastOrDefault()?.Content?.Contains("READY FOR LAUNCH", StringComparison.OrdinalIgnoreCase) ?? false);
        }
    }
}
