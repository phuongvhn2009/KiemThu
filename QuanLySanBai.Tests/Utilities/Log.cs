using NUnit.Framework;

namespace QuanLySanBai.Tests.Utilities;

public static class Log
{
    private static readonly object Sync = new();
    private static string? _logFilePath;

    public static void Configure(string logFilePath)
    {
        lock (Sync)
        {
            _logFilePath = logFilePath;
            var dir = Path.GetDirectoryName(logFilePath);
            if (!string.IsNullOrWhiteSpace(dir)) Directory.CreateDirectory(dir);
        }
    }

    public static void Info(string message) => Write("INFO", message);
    public static void Warn(string message) => Write("WARN", message);
    public static void Error(string message) => Write("ERROR", message);

    private static void Write(string level, string message)
    {
        var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] [T{Environment.CurrentManagedThreadId}] {message}";
        TestContext.Progress.WriteLine(line);
        lock (Sync)
        {
            if (!string.IsNullOrWhiteSpace(_logFilePath))
                File.AppendAllText(_logFilePath, line + Environment.NewLine);
        }
    }
}
