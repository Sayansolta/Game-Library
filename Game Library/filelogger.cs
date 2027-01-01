
namespace GameLibrary;

/// <summary>Singleton pattern: one logger shared by the whole application.</summary>
public sealed class FileLogger : ILogger
{
    private static readonly Lazy<FileLogger> _instance = new(() =>
        new FileLogger(Path.Combine(AppContext.BaseDirectory, "Data", "log.txt")));

    public static FileLogger Instance => _instance.Value;

    private readonly string _path;

    private FileLogger(string path) => _path = path;

    public void Log(string message)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
            File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.NewLine}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging failure must not crash the program.
            Console.WriteLine($"Warning: could not write to log ({ex.Message})");
        }
    }
}