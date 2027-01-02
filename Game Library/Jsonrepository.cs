using GameLibrary;
using System.Text.Json;

namespace GameLibrary;

/// <summary>Repository pattern: hides how records are stored.</summary>
public class JsonRepository<T> : IRepository<T> where T : Entity
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    private readonly string _path;
    private readonly ILogger _logger;

    public JsonRepository(string path, ILogger logger)
    {
        _path = path;
        _logger = logger;
    }

    public List<T> Load()
    {
        if (!File.Exists(_path))
        {
            _logger.Log("Data file not found. Starting with an empty list.");
            return new List<T>();
        }

        try
        {
            var items = JsonSerializer.Deserialize<List<T>>(File.ReadAllText(_path), Options)
                        ?? new List<T>();

            if (items.Any(i => i is null) || items.Select(i => i.Id).Distinct().Count() != items.Count)
                throw new JsonException("File contains empty or duplicate records.");

            _logger.Log($"Loaded {items.Count} record(s).");
            return items;
        }
        catch (Exception ex) when (ex is JsonException or ArgumentException)
        {
            // Keep a copy of the bad file so that the next save does not destroy it.
            var backup = $"{_path}.{DateTime.Now:yyyyMMddHHmmss}.bad";
            File.Copy(_path, backup, overwrite: true);
            _logger.Log($"Malformed data: {ex.Message} Backup saved to {backup}");
            return new List<T>();
        }
    }

    public void Save(IEnumerable<T> items)
    {
        var folder = Path.GetDirectoryName(Path.GetFullPath(_path))!;
        Directory.CreateDirectory(folder);

        // Write to a temporary file first, so a crash cannot leave half a file.
        var temp = _path + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(items.ToList(), Options));
        File.Move(temp, _path, overwrite: true);
    }
}