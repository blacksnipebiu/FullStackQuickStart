namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 对话框服务接口
/// </summary>
public interface IDialogService
{
    /// <summary>
    /// 显示确认对话框
    /// </summary>
    Task<bool> ShowConfirmationAsync(string title, string message);

    /// <summary>
    /// 选择文件
    /// </summary>
    Task<string?> PickFileAsync(string? title = null, string? filter = null);

    /// <summary>
    /// 选择文件夹
    /// </summary>
    Task<string?> PickFolderAsync(string? title = null);

    /// <summary>
    /// 保存文件
    /// </summary>
    Task<string?> SaveFileAsync(string? title = null, string? defaultName = null, string? filter = null);
}
