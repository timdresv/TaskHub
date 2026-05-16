using System.Text.Json;

namespace TaskHub;

public class FileStorage : IDisposable
{
    private readonly string _path;
    private bool _disposed;

    public FileStorage(string path) => _path = path;

    public async Task SaveAsync(IEnumerable<TaskItem> tasks)
    {
        var json = JsonSerializer.Serialize(tasks, new JsonSerializerOptions { WriteIndented = true });
        await File.WriteAllTextAsync(_path, json);
    }

    public async Task<List<TaskItem>> LoadAsync()
    {
        if (!File.Exists(_path))
            return new List<TaskItem>();

        var json = await File.ReadAllTextAsync(_path);
        return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}
