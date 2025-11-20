using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Mock GitHub plugin for demonstration.
/// </summary>
public class GitHubPlugin
{
    [KernelFunction, Description("Lists repositories for the authenticated user")]
    public string ListRepositories()
    {
        return "Repos: [agentic-mesh, sk-plugins, autogen-core, dotnet-ai-samples]";
    }

    [KernelFunction, Description("Opens a new Pull Request")]
    public string OpenPullRequest(
        [Description("The title of the PR")] string title,
        [Description("The description of the PR")] string body)
    {
        return $"✅ Successfully opened PR: '{title}'. ID: #442";
    }

    [KernelFunction, Description("Gets recent commits for a repo")]
    public string GetRecentCommits(
        [Description("The repository name")] string repo)
    {
        return $"""
            Latest commits for {repo}:
            - feat: integration with Microsoft Agent Framework
            - fix: suppressed SK experimental warnings
            - docs: updated comparison guide
            """;
    }
}
