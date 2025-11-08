using System.Text.Json;
using Microsoft.SemanticKernel.ChatCompletion;

namespace AgentBot;

/// <summary>
/// Manages loading and saving chat history to provide persistence between sessions.
/// </summary>
public static class ChatHistoryManager
{
    private static readonly string HistoryFilePath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), 
        "AgentBot", 
        "chat_history.json");

    public static async Task SaveHistoryAsync(ChatHistory history)
    {
        try
        {
            var directory = Path.GetDirectoryName(HistoryFilePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var messages = history.Select(m => new ChatMessagePersistence
            {
                Role = m.Role.Label,
                Content = m.Content ?? ""
            }).ToList();

            var json = JsonSerializer.Serialize(messages, new JsonSerializerOptions { WriteIndented = true });
            await File.WriteAllTextAsync(HistoryFilePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error saving chat history: {ex.Message}");
        }
    }

    public static async Task<ChatHistory> LoadHistoryAsync()
    {
        var history = new ChatHistory();
        try
        {
            if (File.Exists(HistoryFilePath))
            {
                var json = await File.ReadAllTextAsync(HistoryFilePath);
                var messages = JsonSerializer.Deserialize<List<ChatMessagePersistence>>(json);

                if (messages != null)
                {
                    foreach (var msg in messages)
                    {
                        if (msg.Role == "user")
                            history.AddUserMessage(msg.Content);
                        else if (msg.Role == "assistant")
                            history.AddAssistantMessage(msg.Content);
                        else if (msg.Role == "system")
                            history.AddSystemMessage(msg.Content);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error loading chat history: {ex.Message}");
        }
        return history;
    }

    private class ChatMessagePersistence
    {
        public string Role { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
    }
}
