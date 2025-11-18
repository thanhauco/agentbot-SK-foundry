using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Mock Web Search plugin for demonstration. 
/// In a real app, this would use BingConnector or GoogleSearchConnector.
/// </summary>
public class WebSearchPlugin
{
    [KernelFunction, Description("Searches the web for latest news and information")]
    public async Task<string> Search(
        [Description("The search query")] string query)
    {
        // Mocking a search result
        return $"""
            Search results for '{query}':
            1. Semantic Kernel 1.32 Released: Includes new experimental agent framework.
            2. Microsoft Agent Framework Preview: Unifying SK and AutoGen for 2026.
            3. Future of AI Agents: Multi-agent systems are becoming the standard for enterprise automation.
            (Logged at: {DateTime.Now:T})
            """;
    }

    [KernelFunction, Description("Gets current news or trending topics")]
    public string GetTrending()
    {
        return "Trending: Model Context Protocol (MCP), Agentic Mesh, GPT-4o Vision, Semantic Kernel v2.";
    }
}
