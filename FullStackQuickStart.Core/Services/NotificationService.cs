using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Core.Services;

/// <summary>
/// 通知服务实现
/// </summary>
public class NotificationService : INotificationService
{
    public event EventHandler<NotificationEventArgs>? NotificationRequested;

    public void ShowSuccess(string message)
    {
        Show(message, NotificationType.Success);
    }

    public void ShowError(string message)
    {
        Show(message, NotificationType.Error, 5000);
    }

    public void ShowWarning(string message)
    {
        Show(message, NotificationType.Warning, 4000);
    }

    public void ShowInfo(string message)
    {
        Show(message, NotificationType.Info);
    }

    private void Show(string message, NotificationType type, int duration = 3000)
    {
        NotificationRequested?.Invoke(this, new NotificationEventArgs
        {
            Message = message,
            Type = type,
            Duration = duration
        });
    }
}
