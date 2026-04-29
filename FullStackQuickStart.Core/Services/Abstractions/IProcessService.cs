using FullStackQuickStart.Core.Models;

namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 端口占用信息
/// </summary>
public class PortOccupancyInfo
{
    /// <summary>
    /// 端口号
    /// </summary>
    public int Port { get; set; }

    /// <summary>
    /// 是否被占用
    /// </summary>
    public bool IsOccupied { get; set; }

    /// <summary>
    /// 占用该端口的进程ID列表
    /// </summary>
    public List<int> ProcessIds { get; set; } = new();

    /// <summary>
    /// 占用该端口的进程名称列表
    /// </summary>
    public List<string> ProcessNames { get; set; } = new();
}

/// <summary>
/// 进程启动服务接口
/// </summary>
public interface IProcessService
{
    /// <summary>
    /// 启动后端进程
    /// </summary>
    Task<ProcessInfo?> StartBackendAsync(ProjectPreset preset);

    /// <summary>
    /// 启动前端进程
    /// </summary>
    Task<ProcessInfo?> StartFrontendAsync(ProjectPreset preset);

    /// <summary>
    /// 发布后端（dotnet publish）
    /// </summary>
    Task<ProcessInfo?> PublishBackendAsync(ProjectPreset preset);

    /// <summary>
    /// 构建前端
    /// </summary>
    Task<ProcessInfo?> BuildFrontendAsync(ProjectPreset preset);

    /// <summary>
    /// 在浏览器中打开URL
    /// </summary>
    Task OpenInBrowserAsync(string url);

    /// <summary>
    /// 停止进程
    /// </summary>
    Task StopProcessAsync(ProcessInfo process);

    /// <summary>
    /// 停止所有进程
    /// </summary>
    Task StopAllAsync();

    /// <summary>
    /// 获取运行中的进程列表
    /// </summary>
    IReadOnlyList<ProcessInfo> RunningProcesses { get; }

    /// <summary>
    /// 检查端口是否被占用
    /// </summary>
    /// <param name="port">端口号</param>
    /// <returns>端口占用信息</returns>
    Task<PortOccupancyInfo> CheckPortOccupancyAsync(int port);

    /// <summary>
    /// 杀死占用指定端口的进程
    /// </summary>
    /// <param name="port">端口号</param>
    /// <returns>是否成功杀死</returns>
    Task<bool> KillPortOccupantsAsync(int port);

    /// <summary>
    /// 进程输出事件
    /// </summary>
    event EventHandler<ProcessOutputEventArgs>? ProcessOutput;
}

/// <summary>
/// 进程输出事件参数
/// </summary>
public class ProcessOutputEventArgs : EventArgs
{
    public ProcessType ProcessType { get; set; }
    public string Line { get; set; } = "";
    public DateTime Timestamp { get; set; } = DateTime.Now;
}