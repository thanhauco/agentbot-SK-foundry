using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.Agents.Chat;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgentBot;

/// <summary>
/// Orchestrates multiple specialist agents working together using AgentGroupChat.
/// </summary>
public class MultiAgentOrchestrator
{
    private readonly Kernel _kernel;

    public MultiAgentOrchestrator(Kernel kernel)
    {
        _kernel = kernel;
    }

    public async Task RunResearchSessionAsync(string userGoal)
    {
        // 1. Define the Researcher Agent
        ChatCompletionAgent researcher = new()
        {
            Name = "Researcher",
            Instructions = "You are a professional researcher. Your goal is to gather detailed information, use available tools to find facts, and provide a comprehensive report on the user's topic. Focus on accuracy and depth.",
            Kernel = _kernel,
            Arguments = new KernelArguments(new PromptExecutionSettings { FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() })
        };

        // 2. Define the Reviewer Agent
        ChatCompletionAgent reviewer = new()
        {
            Name = "Reviewer",
            Instructions = "You are a critical reviewer. Your goal is to analyze the Researcher's report for gaps, inconsistencies, or lack of clarity. Suggest improvements or ask for more details. Once the report is perfect, say 'APPROVED'.",
            Kernel = _kernel
        };

        // 3. Define the selection strategy (who speaks next)
        // We'll use a simple strategy: Researcher starts, then Reviewer, then back to Researcher if not approved.
        var chat = new AgentGroupChat(researcher, reviewer)
        {
            ExecutionSettings = new()
            {
                TerminationStrategy = new ApprovalTerminationStrategy()
                {
                    Agents = [reviewer],
                    MaximumIterations = 6
                }
            }
        };

        // 4. Start the collaboration
        chat.AddChatMessage(new ChatMessageContent(AuthorRole.User, userGoal));

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n--- 🤝 Multi-Agent Collaboration Started: {userGoal} ---");
        Console.ResetColor();

        await foreach (var content in chat.InvokeAsync())
        {
            Console.ForegroundColor = content.AuthorName == "Researcher" ? ConsoleColor.Blue : ConsoleColor.Green;
            Console.WriteLine($"\n[{content.AuthorName}]:");
            Console.ResetColor();
            Console.WriteLine(content.Content);
            Console.WriteLine(new string('-', 20));
        }

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("\n--- ✅ Collaboration Complete ---");
        Console.ResetColor();
    }

    private class ApprovalTerminationStrategy : TerminationStrategy
    {
        protected override Task<bool> ShouldAgentTerminateAsync(Agent agent, IReadOnlyList<ChatMessageContent> history, CancellationToken cancellationToken)
        {
            // Terminate if the Reviewer says "APPROVED"
            return Task.FromResult(history.LastOrDefault()?.Content?.Contains("APPROVED", StringComparison.OrdinalIgnoreCase) ?? false);
        }
    }
}
