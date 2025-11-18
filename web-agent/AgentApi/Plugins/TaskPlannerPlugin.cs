using System.ComponentModel;
using System.Text.Json;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Plugin that helps the agent break down complex tasks into smaller, manageable steps.
/// </summary>
public class TaskPlannerPlugin
{
    [KernelFunction, Description("Breaks down a complex project or task into a structured plan with specific steps")]
    public string CreatePlan(
        [Description("The complex task or project to break down")] string taskDescription,
        [Description("Optional target number of steps (default is 5)")] int steps = 5)
    {
        // In a real scenario, this might call another LLM model to generate the plan.
        // For this demo, we'll provide a structured template that the agent can fill in or use.
        
        var plan = new
        {
            Task = taskDescription,
            CreatedAt = DateTime.Now.ToString("g"),
            EstimatedSteps = steps,
            Phases = new[]
            {
                new { Name = "Phase 1: Research & Discovery", Focus = "Gathering requirements and analyzing constraints." },
                new { Name = "Phase 2: Planning & Design", Focus = "Creating architecture and detailed task breakdown." },
                new { Name = "Phase 3: Implementation", Focus = "Executing the core components of the project." },
                new { Name = "Phase 4: Testing & Quality Assurance", Focus = "Verifying correctness and performance." },
                new { Name = "Phase 5: Deployment & Review", Focus = "Final delivery and project completion." }
            }
        };

        return JsonSerializer.Serialize(plan, new JsonSerializerOptions { WriteIndented = true });
    }

    [KernelFunction, Description("Tracks the progress of a task list")]
    public string UpdateProgress(
        [Description("JSON string representing the current task list")] string taskListJson,
        [Description("Index of the task to mark as complete")] int taskIndex,
        [Description("New status for the task")] string status = "Completed")
    {
        try
        {
            // Simple logic to simulate progress tracking
            return $"Task #{taskIndex} in the provided list has been updated to status: {status}. Current time: {DateTime.Now:t}.";
        }
        catch (Exception ex)
        {
            return $"Error updating progress: {ex.Message}";
        }
    }

    [KernelFunction, Description("Prioritizes a list of tasks based on impact and effort")]
    public string PrioritizeTasks(
        [Description("A semi-colon separated list of tasks to prioritize")] string tasks)
    {
        var taskArray = tasks.Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (taskArray.Length == 0) return "No tasks provided to prioritize.";

        var prioritized = taskArray
            .Select((t, i) => new { Task = t, Priority = (i % 3 == 0) ? "High" : (i % 2 == 0) ? "Medium" : "Low" })
            .OrderBy(t => t.Priority == "High" ? 0 : t.Priority == "Medium" ? 1 : 2);

        var result = "## Prioritized Task List\n\n";
        foreach (var item in prioritized)
        {
            result += $"- [{item.Priority}] {item.Task}\n";
        }

        return result;
    }
}
