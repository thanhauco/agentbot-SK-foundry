using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace AgentBot.Plugins;

/// <summary>
/// Plugin that provides file system operations.
/// </summary>
public class FilePlugin
{
    private readonly string _workingDirectory;

    public FilePlugin()
    {
        _workingDirectory = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "AgentBot", "Files");
        Directory.CreateDirectory(_workingDirectory);
    }

    [KernelFunction, Description("Reads the contents of a text file")]
    public string ReadFile(
        [Description("The name of the file to read")] string fileName)
    {
        try
        {
            var filePath = GetSafePath(fileName);
            if (!File.Exists(filePath))
                return $"Error: File '{fileName}' not found.";

            var content = File.ReadAllText(filePath);
            return $"Contents of '{fileName}':\n\n{content}";
        }
        catch (Exception ex)
        {
            return $"Error reading file: {ex.Message}";
        }
    }

    [KernelFunction, Description("Writes content to a text file, creating it if it doesn't exist")]
    public string WriteFile(
        [Description("The name of the file to write")] string fileName,
        [Description("The content to write to the file")] string content)
    {
        try
        {
            var filePath = GetSafePath(fileName);
            File.WriteAllText(filePath, content);
            return $"Successfully wrote {content.Length} characters to '{fileName}'.";
        }
        catch (Exception ex)
        {
            return $"Error writing file: {ex.Message}";
        }
    }

    [KernelFunction, Description("Appends content to an existing file")]
    public string AppendToFile(
        [Description("The name of the file to append to")] string fileName,
        [Description("The content to append")] string content)
    {
        try
        {
            var filePath = GetSafePath(fileName);
            File.AppendAllText(filePath, content);
            return $"Successfully appended {content.Length} characters to '{fileName}'.";
        }
        catch (Exception ex)
        {
            return $"Error appending to file: {ex.Message}";
        }
    }

    [KernelFunction, Description("Lists all files in the agent's working directory")]
    public string ListFiles()
    {
        try
        {
            var files = Directory.GetFiles(_workingDirectory);
            if (files.Length == 0)
                return "No files found in the working directory.";

            var fileList = files.Select(f => {
                var info = new FileInfo(f);
                return $"  📄 {info.Name} ({FormatFileSize(info.Length)}, modified {info.LastWriteTime:g})";
            });

            return $"Files in working directory:\n{string.Join("\n", fileList)}";
        }
        catch (Exception ex)
        {
            return $"Error listing files: {ex.Message}";
        }
    }

    [KernelFunction, Description("Deletes a file from the working directory")]
    public string DeleteFile(
        [Description("The name of the file to delete")] string fileName)
    {
        try
        {
            var filePath = GetSafePath(fileName);
            if (!File.Exists(filePath))
                return $"Error: File '{fileName}' not found.";

            File.Delete(filePath);
            return $"Successfully deleted '{fileName}'.";
        }
        catch (Exception ex)
        {
            return $"Error deleting file: {ex.Message}";
        }
    }

    [KernelFunction, Description("Gets information about the working directory")]
    public string GetWorkingDirectory()
    {
        return $"Working directory: {_workingDirectory}";
    }

    private string GetSafePath(string fileName)
    {
        // Prevent directory traversal attacks
        var safeName = Path.GetFileName(fileName);
        return Path.Combine(_workingDirectory, safeName);
    }

    private static string FormatFileSize(long bytes)
    {
        string[] sizes = ["B", "KB", "MB", "GB"];
        int order = 0;
        double size = bytes;
        while (size >= 1024 && order < sizes.Length - 1)
        {
            order++;
            size /= 1024;
        }
        return $"{size:0.##} {sizes[order]}";
    }
}
