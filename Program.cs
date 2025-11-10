using Microsoft.Extensions.Configuration;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Agents;
using Microsoft.SemanticKernel.ChatCompletion;
using AgentBot.Plugins;

namespace AgentBot;

class Program
{
    static async Task Main(string[] args)
    {
        // Load configuration
        var configuration = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var endpoint = configuration["AzureOpenAI:Endpoint"] 
            ?? throw new InvalidOperationException("AzureOpenAI:Endpoint is required");
        var deploymentName = configuration["AzureOpenAI:DeploymentName"] 
            ?? throw new InvalidOperationException("AzureOpenAI:DeploymentName is required");
        var apiKey = configuration["AzureOpenAI:ApiKey"] 
            ?? throw new InvalidOperationException("AzureOpenAI:ApiKey is required");
        
        var agentName = configuration["Agent:Name"] ?? "Assistant";
        var agentInstructions = configuration["Agent:Instructions"] 
            ?? "You are a helpful AI assistant.";

        // Build the Semantic Kernel
        var builder = Kernel.CreateBuilder();
        
        builder.AddAzureOpenAIChatCompletion(
            deploymentName: deploymentName,
            endpoint: endpoint,
            apiKey: apiKey
        );

        // Add plugins (including Phase 2 plugins)
        builder.Plugins.AddFromType<TimePlugin>();
        builder.Plugins.AddFromType<WeatherPlugin>();
        builder.Plugins.AddFromType<CalculatorPlugin>();
        builder.Plugins.AddFromType<FilePlugin>();
        builder.Plugins.AddFromType<TaskPlannerPlugin>();

        var kernel = builder.Build();

        // Create orchestrator for Phase 2 multi-agent features
        var orchestrator = new MultiAgentOrchestrator(kernel);

        // Create the agent
        ChatCompletionAgent agent = new()
        {
            Name = agentName,
            Instructions = agentInstructions,
            Kernel = kernel,
            Arguments = new KernelArguments(
                new PromptExecutionSettings 
                { 
                    FunctionChoiceBehavior = FunctionChoiceBehavior.Auto() 
                }
            )
        };

        // Create chat history for conversation context (Load from persistence in Phase 2)
        ChatHistory chatHistory = await ChatHistoryManager.LoadHistoryAsync();
        if (chatHistory.Count == 0)
        {
            // Initial greeting if no history
            Console.WriteLine("Starting new session...");
        }
        else
        {
            Console.WriteLine($"Restored session with {chatHistory.Count} messages.");
        }

        // Display welcome message (Enhanced for Phase 2)
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("╔══════════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     🚀 Agent Bot v2.1 - Multi-Agent Orchestration            ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  Phase 2 Advanced Capabilities:                             ║");
        Console.WriteLine("║  • 🤝 Multi-Agent: Use '/research [topic]' for a team effort ║");
        Console.WriteLine("║  • 🔧 Core Tools: Time, Weather, Math                       ║");
        Console.WriteLine("║  • 📂 File Ops: Read/Write/List files                       ║");
        Console.WriteLine("║  • 📋 Task Planning: Create and prioritize plans            ║");
        Console.WriteLine("║  • 💾 Persistence: Session history is saved/loaded         ║");
        Console.WriteLine("╠══════════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  Type 'exit' to quit | '/research' for agent collaboration  ║");
        Console.WriteLine("╚══════════════════════════════════════════════════════════════╝");
        Console.ResetColor();
        Console.WriteLine();

        // Main conversation loop
        while (true)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Write("You: ");
            Console.ResetColor();
            
            var userInput = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(userInput))
                continue;

            if (userInput.Equals("exit", StringComparison.OrdinalIgnoreCase) ||
                userInput.Equals("quit", StringComparison.OrdinalIgnoreCase))
            {
                // Save history before exiting
                await ChatHistoryManager.SaveHistoryAsync(chatHistory);
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("\n💾 History saved. Goodbye! Have a great day!");
                Console.ResetColor();
                break;
            }

            // Handle Slash Commands
            if (userInput.StartsWith("/research ", StringComparison.OrdinalIgnoreCase))
            {
                var topic = userInput.Substring(10);
                await orchestrator.RunResearchSessionAsync(topic);
                continue;
            }

            // Add user message to history
            chatHistory.AddUserMessage(userInput);


            try
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write($"\n{agentName}: ");
                Console.ResetColor();

                // Stream the response for better UX
                string fullResponse = "";
                await foreach (var response in agent.InvokeStreamingAsync(chatHistory))
                {
                    var content = response.Content;
                    if (!string.IsNullOrEmpty(content))
                    {
                        Console.Write(content);
                        fullResponse += content;
                    }
                }

                // Add assistant response to history
                if (!string.IsNullOrEmpty(fullResponse))
                {
                    chatHistory.AddAssistantMessage(fullResponse);
                }

                Console.WriteLine("\n");
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"\n❌ Error: {ex.Message}");
                Console.ResetColor();
                Console.WriteLine();
            }
        }
    }
}

