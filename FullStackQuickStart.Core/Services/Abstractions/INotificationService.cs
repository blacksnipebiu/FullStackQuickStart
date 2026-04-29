namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 通知服务接口
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// 显示成功消息
    /// </summary>
    void ShowSuccess(string message);

    /// <summary>
    /// 显示错误消息
    /// </summary>
    void ShowError(string message);

    /// <summary>
    /// 显示警告消息
    /// </summary>
    void ShowWarning(string message);

    /// <summary>
    /// 显示信息消息
    /// </summary>
    void ShowInfo(string message);

    /// <summary>
    /// 通知请求事件
    /// </summary>
    event EventHandler<NotificationEventArgs>? NotificationRequested;
}

/// <summary>
/// 通知事件参数
/// </summary>
public class NotificationEventArgs : EventArgs
{
    public string Message { get; set; } = "";
    public NotificationType Type { get; set; }
    public int Duration { get; set; } = 3000;
}

/// <summary>
/// 通知类型
/// </summary>
public enum NotificationType
{
    Success,
    Error,
    Warning,
    Info
}
