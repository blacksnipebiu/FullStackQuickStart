using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Core.Services;

/// <summary>
/// 日志服务实现
/// </summary>
public class LoggerService : ILoggerService
{
    private readonly string _logPath;
    private readonly object _lock = new();

    public LoggerService()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var logDir = Path.Combine(appData, "FullStackQuickStart", "logs");
        Directory.CreateDirectory(logDir);
        _logPath = Path.Combine(logDir, $"log_{DateTime.Now:yyyyMMdd}.txt");
    }

    public void Info(string message) => WriteLog("INFO", message);
    public void Warning(string message) => WriteLog("WARN", message);
    public void Error(string message) => WriteLog("ERROR", message);
    public void Debug(string message) => WriteLog("DEBUG", message);

    public void Error(string message, Exception ex)
    {
        WriteLog("ERROR", $"{message}\n异常类型: {ex.GetType().Name}\n消息: {ex.Message}\n堆栈: {ex.StackTrace}");
    }

    private void WriteLog(string level, string message)
    {
        var logLine = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}] [{level}] {message}";
        lock (_lock)
        {
            File.AppendAllText(_logPath, logLine + Environment.NewLine);
        }
    }
}
