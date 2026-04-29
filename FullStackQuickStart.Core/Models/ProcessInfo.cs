namespace FullStackQuickStart.Core.Models;

/// <summary>
/// 运行中的进程信息
/// </summary>
public class ProcessInfo
{
    public int ProcessId { get; set; }
    public string Name { get; set; } = "";
    public ProcessType Type { get; set; }
    public DateTime StartTime { get; set; }
    public bool IsRunning { get; set; }
}

/// <summary>
/// 进程类型
/// </summary>
public enum ProcessType
{
    Backend,
    Frontend,
    Publish,
    Build
}
