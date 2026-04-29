namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 文件对话框服务接口
/// </summary>
public interface IFileDialogService
{
    /// <summary>
    /// 打开文件选择对话框
    /// </summary>
    Task<string?> OpenFileAsync(string title, string filter);

    /// <summary>
    /// 打开文件夹选择对话框
    /// </summary>
    Task<string?> OpenFolderAsync(string title);

    /// <summary>
    /// 保存文件对话框
    /// </summary>
    Task<string?> SaveFileAsync(string title, string defaultFileName, string filter);

    /// <summary>
    /// 显示确认对话框
    /// </summary>
    /// <param name="title">对话框标题</param>
    /// <param name="message">确认消息</param>
    /// <returns>用户点击确认返回 true，取消返回 false</returns>
    Task<bool> ShowConfirmationAsync(string title, string message);
}