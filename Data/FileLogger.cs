using TaskTracker.Interfaces;
namespace TaskTracker.Data;
// SINGLETON PATTERN: only one logger object exists in the whole program.
public sealed class FileLogger : ILogger
{
    private static readonly Lazy<FileLogger> _instance =
        new(() => new FileLogger(Path.Combine(AppContext.BaseDirectory, "log.txt")));
    public static FileLogger Instance => _instance.Value;
    private readonly string _path;
    private FileLogger(string path) => _path = path;   // private: no "new" from outside
    public void Log(string message)
    {
        try
        {
            NewLine}");
        }
    File.AppendAllText(_path, $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}{Environment.
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // A logging problem must never crash the program.
            Console.WriteLine($"Warning: could not write log ({ex.Message})");
        }
    }
}