using System.Text.Json;
using TaskHub.Models;

namespace TaskHub.Services;

public static class FileStorage
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };
    public static async Task SaveAsync(IReadOnlyList<TaskItem> tasks, string filePath)
    {
        string? directoryPath = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrWhiteSpace(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }
        string json = JsonSerializer.Serialize(tasks, JsonOptions);
        await File.WriteAllTextAsync(filePath, json);
    }

    public static async Task<List<TaskItem>> LoadAsync(string filePath)
    {
        if (!File.Exists(filePath))
            return [];

        string json = await File.ReadAllTextAsync(filePath);

        List<TaskItem>? tasks = JsonSerializer.Deserialize<List<TaskItem>>(json, JsonOptions);

        return tasks ?? [];
    }
}
