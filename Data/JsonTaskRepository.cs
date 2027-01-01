using System.Text.Json;
using System.Text.Json.Serialization;
using TaskTracker.Interfaces;
using TaskTracker.Models;
namespace TaskTracker.Data;

public class JsonTaskRepository : ITaskRepository
{
    private readonly string _path;
    private readonly ILogger _logger;
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,                        // readable file
        Converters = { new JsonStringEnumConverter() } // "High" instead of 3
    };
    public JsonTaskRepository(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }
    public List<WorkItem> Load()
    {
        // Missing file is normal on the first run.
        if (!File.Exists(_path))
        {
            _logger.Log("No data file found. Starting with an empty list.");
            return new List<WorkItem>();
        }
        try
        {
        }
            string json = File.ReadAllText(_path);
        var items = JsonSerializer.Deserialize<List<WorkItem>>(json, Options) ?? new();
        // Valid JSON can still hold bad values, so check the records too.
        bool bad = items.Any(i => i is null || i.Id <= 0 || string.IsNullOrWhiteSpace(i.Title)
                                  || string.IsNullOrWhiteSpace(i.Assignee)
                                  || !Enum.IsDefined(i.Priority) || !Enum.IsDefined(i.Status))
                   || items.Select(i => i.Id).Distinct().Count() != items.Count;
        if (bad) throw new JsonException("The file contains invalid records.");
        return items;
        catch (Exception ex) when(ex is JsonException or NotSupportedException)
        {
            // Keep a copy of the damaged file so the data is not lost.
            // If this copy fails, the error goes up and the program stops safely.
            string backup = $"{_path}.{DateTime.Now:yyyyMMddHHmmss}.bak";
            File.Copy(_path, backup, true);
            _logger.Log($"Malformed data file backed up to {backup}: {ex.Message}");
            Console.WriteLine($"Warning: data file was damaged. Backup saved as {backup}");
            return new List<WorkItem>();
        }
    }
    public void Save(IEnumerable<WorkItem> items)
    {
        // Write a temporary file first, then swap. A crash cannot leave half a file.
        string temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(items.ToList(), Options));
        File.Move(temp, _path, true);
    }
}