namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 日志服务接口
/// </summary>
public interface ILoggerService
{
    void Info(string message);
    void Warning(string message);
    void Error(string message);
    void Error(string message, Exception ex);
    void Debug(string message);
}
