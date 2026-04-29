using System;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Platform.Storage;
using Avalonia.Themes.Fluent;
using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Services;

/// <summary>
/// 文件对话框服务实现
/// </summary>
public class FileDialogService : IFileDialogService
{
    private readonly Func<TopLevel?> _getTopLevel;

    public FileDialogService(Func<TopLevel?> getTopLevel)
    {
        _getTopLevel = getTopLevel;
    }

    public async Task<string?> OpenFileAsync(string title, string filter)
    {
        var topLevel = _getTopLevel();
        if (topLevel?.StorageProvider == null)
            return null;

        var result = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = title,
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
                new FilePickerFileType(filter.TrimStart('*').ToUpperInvariant())
                {
                    Patterns = new[] { filter }
                }
            }
        });

        return result.Count > 0 ? result[0].Path.LocalPath : null;
    }

    public async Task<string?> OpenFolderAsync(string title)
    {
        var topLevel = _getTopLevel();
        if (topLevel?.StorageProvider == null)
            return null;

        var result = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
        {
            Title = title,
            AllowMultiple = false
        });

        return result.Count > 0 ? result[0].Path.LocalPath : null;
    }

    public async Task<string?> SaveFileAsync(string title, string defaultFileName, string filter)
    {
        var topLevel = _getTopLevel();
        if (topLevel?.StorageProvider == null)
            return null;

        var result = await topLevel.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = title,
            SuggestedFileName = defaultFileName,
            FileTypeChoices = new[]
            {
                new FilePickerFileType(filter.TrimStart('*').ToUpperInvariant())
                {
                    Patterns = new[] { filter }
                }
            }
        });

        return result?.Path.LocalPath;
    }

    public async Task<bool> ShowConfirmationAsync(string title, string message)
    {
        var topLevel = _getTopLevel();
        if (topLevel is not Window window)
            return false;

        var tcs = new TaskCompletionSource<bool>();

        var dialog = new Window
        {
            Title = title,
            Width = 420,
            Height = 200,
            WindowStartupLocation = WindowStartupLocation.CenterOwner,
            CanResize = false,
            Background = window.Background
        };

        var confirmButton = new Button
        {
            Content = "确认结束",
            Padding = new Avalonia.Thickness(20, 8),
            Classes = { "primary" }
        };
        confirmButton.Click += (_, _) =>
        {
            tcs.SetResult(true);
            dialog.Close();
        };

        var cancelButton = new Button
        {
            Content = "取消",
            Padding = new Avalonia.Thickness(20, 8)
        };
        cancelButton.Click += (_, _) =>
        {
            tcs.SetResult(false);
            dialog.Close();
        };

        dialog.Content = new Border
        {
            Padding = new Avalonia.Thickness(20),
            Child = new StackPanel
            {
                VerticalAlignment = VerticalAlignment.Center,
                Spacing = 20,
                Children =
                {
                    new TextBlock
                    {
                        Text = message,
                        TextWrapping = TextWrapping.Wrap,
                        FontSize = 14
                    },
                    new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = HorizontalAlignment.Right,
                        Spacing = 10,
                        Children = { confirmButton, cancelButton }
                    }
                }
            }
        };

        dialog.Closed += (_, _) =>
        {
            if (!tcs.Task.IsCompleted)
                tcs.SetResult(false);
        };

        await dialog.ShowDialog(window);

        return await tcs.Task;
    }
}