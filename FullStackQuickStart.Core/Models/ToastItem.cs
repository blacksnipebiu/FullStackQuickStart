namespace FullStackQuickStart.Core.Models;

/// <summary>
/// Toast 通知项
/// </summary>
public class ToastItem : IDisposable
{
    private readonly Action<ToastItem>? _onDismiss;
    private readonly System.Timers.Timer _timer;

    public string Message { get; }
    public string Type { get; } // success, error, warning, info

    public ToastItem(string message, string type, Action<ToastItem>? onDismiss = null)
    {
        Message = message;
        Type = type;
        _onDismiss = onDismiss;
        _timer = new System.Timers.Timer(3000) { AutoReset = false };
        _timer.Elapsed += (_, _) => _onDismiss?.Invoke(this);
    }

    public void StartTimer(int durationMs = 3000)
    {
        _timer.Interval = durationMs;
        _timer.Start();
    }

    public void Dispose()
    {
        _timer.Dispose();
    }
}
