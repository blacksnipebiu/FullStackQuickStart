using System.Collections.ObjectModel;
using System.Reflection;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FullStackQuickStart.Core.Models;
using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Core.ViewModels;

/// <summary>
/// 主窗口 ViewModel
/// </summary>
public partial class MainViewModel : ObservableObject
{
    private readonly IConfigService _configService;
    private readonly INotificationService _notificationService;
    private readonly IProcessService _processService;
    private readonly IFileDialogService _fileDialogService;

    [ObservableProperty]
    private bool _isDarkMode = true;

    [ObservableProperty]
    private ProjectPreset? _selectedPreset;

    [ObservableProperty]
    private bool _isEditing;

    [ObservableProperty]
    private ProjectPreset? _editingPreset;

    [ObservableProperty]
    private string _backendLog = "";

    [ObservableProperty]
    private string _frontendLog = "";

    [ObservableProperty]
    private string _publishLog = "";

    [ObservableProperty]
    private string _buildLog = "";

    [ObservableProperty]
    private bool _isRunning;

    [ObservableProperty]
    private bool _isBackendRunning;

    [ObservableProperty]
    private bool _isFrontendRunning;

    [ObservableProperty]
    private bool _isPublishing;

    [ObservableProperty]
    private bool _isBuildingFrontend;

    [ObservableProperty]
    private int _activeLogTab;

    public ObservableCollection<ProjectPreset> Presets { get; } = new();
    public ObservableCollection<ToastItem> Toasts { get; } = new();
    public ObservableCollection<ProcessInfo> RunningProcesses { get; } = new();

    public string AppVersion => $"v{Assembly.GetExecutingAssembly().GetName().Version?.ToString(3) ?? "1.0.0"}";

    public MainViewModel(
        IConfigService configService,
        INotificationService notificationService,
        IProcessService processService,
        IFileDialogService fileDialogService)
    {
        _configService = configService;
        _notificationService = notificationService;
        _processService = processService;
        _fileDialogService = fileDialogService;

        // 加载预设
        LoadPresets();

        // 订阅通知事件
        _notificationService.NotificationRequested += OnNotificationRequested;

        // 订阅进程输出事件
        _processService.ProcessOutput += OnProcessOutput;

        // 设置主题
        IsDarkMode = _configService.Current.IsDarkMode;
    }

    private void LoadPresets()
    {
        Presets.Clear();
        foreach (var preset in _configService.Current.Presets)
        {
            Presets.Add(preset);
        }

        // 恢复上次选择的预设
        if (!string.IsNullOrEmpty(_configService.Current.LastOpenedPresetName))
        {
            SelectedPreset = Presets.FirstOrDefault(p => p.Name == _configService.Current.LastOpenedPresetName);
        }
    }

    private void OnNotificationRequested(object? sender, NotificationEventArgs e)
    {
        var toast = new ToastItem(e.Message, e.Type.ToString().ToLower(), t => Toasts.Remove(t));
        Toasts.Insert(0, toast);
        toast.StartTimer(e.Duration);
    }

    private void OnProcessOutput(object? sender, ProcessOutputEventArgs e)
    {
        var logLine = $"[{e.Timestamp:HH:mm:ss}] {e.Line}";
        switch (e.ProcessType)
        {
            case ProcessType.Backend:
                BackendLog += logLine + Environment.NewLine;
                break;
            case ProcessType.Frontend:
                FrontendLog += logLine + Environment.NewLine;
                break;
            case ProcessType.Publish:
                PublishLog += logLine + Environment.NewLine;
                break;
            case ProcessType.Build:
                BuildLog += logLine + Environment.NewLine;
                break;
        }
    }

    #region 主题切换

    [RelayCommand]
    private void ToggleTheme()
    {
        IsDarkMode = !IsDarkMode;
        _configService.Update(c => c.IsDarkMode = IsDarkMode);
    }

    #endregion

    #region 预设管理

    [RelayCommand]
    private void AddPreset()
    {
        EditingPreset = new ProjectPreset { Name = "新预设" };
        IsEditing = true;
    }

    // 编辑时保存对原对象的引用，用于取消编辑时恢复
    private ProjectPreset? _originalPreset;

    [RelayCommand]
    private void EditPreset()
    {
        if (SelectedPreset == null) return;

        // 使用 Clone 方法
        _originalPreset = SelectedPreset;
        EditingPreset = SelectedPreset.Clone();
        IsEditing = true;
    }

    private bool _isSaving;

    [RelayCommand]
    private void SavePreset()
    {
        if (EditingPreset == null || _isSaving) return;

        _isSaving = true;
        try
        {
            if (_originalPreset != null)
            {
                // 编辑模式：将原对象替换为新对象
                var index = Presets.IndexOf(_originalPreset);
                if (index >= 0)
                {
                    Presets[index] = EditingPreset;
                }
                _originalPreset = null;
            }
            else
            {
                // 新增模式
                Presets.Add(EditingPreset);
            }

            // 更新选中项指向新对象（不触发保存）
            SetSelectedPresetWithoutSave(EditingPreset);

            // 保存到配置
            _configService.Update(c =>
            {
                c.Presets.Clear();
                c.Presets.AddRange(Presets);
            });

            IsEditing = false;
            EditingPreset = null;
            _notificationService.ShowSuccess("预设已保存");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SavePreset 崩溃: {ex}");
            _notificationService.ShowError($"保存失败: {ex.Message}");
        }
        finally
        {
            _isSaving = false;
        }
    }

    [RelayCommand]
    private void CancelEdit()
    {
        _originalPreset = null;
        IsEditing = false;
        EditingPreset = null;
    }

    [RelayCommand]
    private async Task DeletePresetAsync()
    {
        if (SelectedPreset == null) return;

        Presets.Remove(SelectedPreset);

        _configService.Update(c =>
        {
            c.Presets.Clear();
            c.Presets.AddRange(Presets);
        });

        SelectedPreset = null;
        _notificationService.ShowInfo("预设已删除");
    }

    [RelayCommand]
    private void ClonePreset()
    {
        if (SelectedPreset == null) return;

        var cloned = SelectedPreset.Clone();
        cloned.Name = $"{SelectedPreset.Name} (副本)";
        Presets.Add(cloned);

        _configService.Update(c =>
        {
            c.Presets.Clear();
            c.Presets.AddRange(Presets);
        });

        SelectedPreset = cloned;
        _notificationService.ShowSuccess("预设已克隆");
    }

    [RelayCommand]
    private async Task ImportPresetsAsync()
    {
        var path = await _fileDialogService.OpenFileAsync("导入预设文件", "*.json");
        if (path == null) return;

        try
        {
            var json = await File.ReadAllTextAsync(path);
            var imported = System.Text.Json.JsonSerializer.Deserialize<Models.AppConfig>(json, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase,
                PropertyNameCaseInsensitive = true
            });

            if (imported?.Presets != null)
            {
                foreach (var preset in imported.Presets)
                {
                    // 避免重名
                    preset.Name = $"{preset.Name}";
                    Presets.Add(preset);
                }

                _configService.Update(c =>
                {
                    c.Presets.Clear();
                    c.Presets.AddRange(Presets);
                });

                _notificationService.ShowSuccess($"已导入 {imported.Presets.Count} 个预设");
            }
        }
        catch (Exception ex)
        {
            _notificationService.ShowError($"导入失败: {ex.Message}");
        }
    }

    [RelayCommand]
    private async Task ExportPresetsAsync()
    {
        var path = await _fileDialogService.SaveFileAsync("导出预设", "presets.json", "*.json");
        if (path == null) return;

        try
        {
            var config = new Models.AppConfig
            {
                Presets = Presets.ToList()
            };

            var json = System.Text.Json.JsonSerializer.Serialize(config, new System.Text.Json.JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });

            await File.WriteAllTextAsync(path, json);
            _notificationService.ShowSuccess("预设已导出");
        }
        catch (Exception ex)
        {
            _notificationService.ShowError($"导出失败: {ex.Message}");
        }
    }

    #endregion

    #region 进程控制

    /// <summary>
    /// 检查端口占用并询问用户是否结束占用进程。
    /// 返回 true 表示端口已可用（未被占用 或 用户选择杀进程且成功），false 表示应取消启动。
    /// </summary>
    private async Task<bool> EnsurePortAvailableAsync(int port, string portLabel)
    {
        var occupancy = await _processService.CheckPortOccupancyAsync(port);
        if (!occupancy.IsOccupied) return true;

        var processList = string.Join("\n", occupancy.ProcessNames);
        var message = $"端口 {port}（{portLabel}）已被以下进程占用：\n\n{processList}\n\n是否结束这些进程以继续启动？";

        var confirmed = await _fileDialogService.ShowConfirmationAsync("端口被占用", message);
        if (!confirmed)
        {
            _notificationService.ShowInfo("已取消启动");
            return false;
        }

        var killed = await _processService.KillPortOccupantsAsync(port);
        if (!killed)
        {
            _notificationService.ShowError($"无法结束占用端口 {port} 的进程，请手动关闭后重试");
            return false;
        }

        _notificationService.ShowSuccess($"已结束占用端口 {port} 的进程");
        return true;
    }

    [RelayCommand]
    private async Task StartAllAsync()
    {
        if (SelectedPreset == null)
        {
            _notificationService.ShowWarning("请先选择一个预设");
            return;
        }

        if (IsRunning)
        {
            _notificationService.ShowWarning("进程已在运行中");
            return;
        }

        // 检查后端端口
        if (!await EnsurePortAvailableAsync(SelectedPreset.BackendPort, "后端"))
            return;

        // 检查前端端口
        if (!await EnsurePortAvailableAsync(SelectedPreset.FrontendPort, "前端"))
            return;

        BackendLog = "";
        FrontendLog = "";

        var backend = await _processService.StartBackendAsync(SelectedPreset);
        var frontend = await _processService.StartFrontendAsync(SelectedPreset);

        if (backend != null)
        {
            RunningProcesses.Add(backend);
            IsBackendRunning = true;
        }
        if (frontend != null)
        {
            RunningProcesses.Add(frontend);
            IsFrontendRunning = true;
        }

        IsRunning = IsBackendRunning || IsFrontendRunning;

        if (IsRunning)
        {
            _notificationService.ShowSuccess("启动成功");
        }
        else
        {
            _notificationService.ShowError("启动失败");
        }
    }

    [RelayCommand]
    private async Task StopAllAsync()
    {
        await _processService.StopAllAsync();
        RunningProcesses.Clear();
        IsRunning = false;
        IsBackendRunning = false;
        IsFrontendRunning = false;
        _notificationService.ShowInfo("已停止所有进程");
    }

    [RelayCommand]
    private async Task StartBackendAsync()
    {
        if (SelectedPreset == null)
        {
            _notificationService.ShowWarning("请先选择一个预设");
            return;
        }

        if (IsBackendRunning)
        {
            _notificationService.ShowWarning("后端已在运行中");
            return;
        }

        // 检查后端端口
        if (!await EnsurePortAvailableAsync(SelectedPreset.BackendPort, "后端"))
            return;

        BackendLog = "";
        var backend = await _processService.StartBackendAsync(SelectedPreset);

        if (backend != null)
        {
            RunningProcesses.Add(backend);
            IsBackendRunning = true;
            IsRunning = IsBackendRunning || IsFrontendRunning;
            _notificationService.ShowSuccess("后端启动成功");
        }
        else
        {
            _notificationService.ShowError("后端启动失败");
        }
    }

    [RelayCommand]
    private async Task StartFrontendAsync()
    {
        if (SelectedPreset == null)
        {
            _notificationService.ShowWarning("请先选择一个预设");
            return;
        }

        if (IsFrontendRunning)
        {
            _notificationService.ShowWarning("前端已在运行中");
            return;
        }

        // 检查前端端口
        if (!await EnsurePortAvailableAsync(SelectedPreset.FrontendPort, "前端"))
            return;

        FrontendLog = "";
        var frontend = await _processService.StartFrontendAsync(SelectedPreset);

        if (frontend != null)
        {
            RunningProcesses.Add(frontend);
            IsFrontendRunning = true;
            IsRunning = IsBackendRunning || IsFrontendRunning;
            _notificationService.ShowSuccess("前端启动成功");
        }
        else
        {
            _notificationService.ShowError("前端启动失败");
        }
    }

    [RelayCommand]
    private async Task StopBackendAsync()
    {
        var backendProcess = RunningProcesses.FirstOrDefault(p => p.Type == ProcessType.Backend);
        if (backendProcess != null)
        {
            await _processService.StopProcessAsync(backendProcess);
            RunningProcesses.Remove(backendProcess);
        }
        IsBackendRunning = false;
        IsRunning = IsBackendRunning || IsFrontendRunning;
        _notificationService.ShowInfo("后端已停止");
    }

    [RelayCommand]
    private async Task StopFrontendAsync()
    {
        var frontendProcess = RunningProcesses.FirstOrDefault(p => p.Type == ProcessType.Frontend);
        if (frontendProcess != null)
        {
            await _processService.StopProcessAsync(frontendProcess);
            RunningProcesses.Remove(frontendProcess);
        }
        IsFrontendRunning = false;
        IsRunning = IsBackendRunning || IsFrontendRunning;
        _notificationService.ShowInfo("前端已停止");
    }

    [RelayCommand]
    private async Task PublishBackendAsync()
    {
        if (SelectedPreset == null)
        {
            _notificationService.ShowWarning("请先选择一个预设");
            return;
        }

        if (IsPublishing)
        {
            _notificationService.ShowWarning("发布已在进行中");
            return;
        }

        PublishLog = "";
        IsPublishing = true;

        var result = await _processService.PublishBackendAsync(SelectedPreset);

        if (result != null)
        {
            RunningProcesses.Add(result);
            _notificationService.ShowSuccess("发布已开始");
        }
        else
        {
            _notificationService.ShowError("发布启动失败");
        }

        IsPublishing = false;
    }

    [RelayCommand]
    private async Task BuildFrontendAsync()
    {
        if (SelectedPreset == null)
        {
            _notificationService.ShowWarning("请先选择一个预设");
            return;
        }

        if (IsBuildingFrontend)
        {
            _notificationService.ShowWarning("构建已在进行中");
            return;
        }

        BuildLog = "";
        IsBuildingFrontend = true;

        var result = await _processService.BuildFrontendAsync(SelectedPreset);

        if (result != null)
        {
            RunningProcesses.Add(result);
            _notificationService.ShowSuccess("构建已开始");
        }
        else
        {
            _notificationService.ShowError("构建启动失败");
        }

        IsBuildingFrontend = false;
    }

    [RelayCommand]
    private async Task OpenInBrowserAsync()
    {
        if (SelectedPreset == null) return;

        var scheme = SelectedPreset.DotnetEnableSsl ? "https" : "http";
        await _processService.OpenInBrowserAsync($"{scheme}://localhost:{SelectedPreset.BackendPort}");
    }

    [RelayCommand]
    private async Task OpenFrontendInBrowserAsync()
    {
        if (SelectedPreset == null) return;
        await _processService.OpenInBrowserAsync($"http://localhost:{SelectedPreset.FrontendPort}");
    }

    #endregion

    #region 文件浏览

    [RelayCommand]
    private async Task BrowseDotnetProjectAsync()
    {
        var path = await _fileDialogService.OpenFileAsync("选择 .NET 项目文件", "*.csproj");
        if (path != null && EditingPreset != null)
        {
            EditingPreset.DotnetProjectPath = path;
        }
    }

    [RelayCommand]
    private async Task BrowseFrontendAsync()
    {
        var path = await _fileDialogService.OpenFolderAsync("选择前端项目目录");
        if (path != null && EditingPreset != null)
        {
            EditingPreset.FrontendPath = path;
        }
    }

    [RelayCommand]
    private async Task BrowsePublishOutputAsync()
    {
        var path = await _fileDialogService.OpenFolderAsync("选择发布输出目录");
        if (path != null && EditingPreset != null)
        {
            EditingPreset.DotnetPublishOutputPath = path;
        }
    }

    #endregion

    #region 日志控制

    [RelayCommand]
    private void ClearBackendLog() => BackendLog = "";

    [RelayCommand]
    private void ClearFrontendLog() => FrontendLog = "";

    [RelayCommand]
    private void ClearPublishLog() => PublishLog = "";

    [RelayCommand]
    private void ClearBuildLog() => BuildLog = "";

    #endregion

    // 不触发保存的选中项更新
    private void SetSelectedPresetWithoutSave(ProjectPreset? preset)
    {
        _selectedPreset = preset;
        OnPropertyChanged(nameof(SelectedPreset));
    }

    partial void OnSelectedPresetChanged(ProjectPreset? value)
    {
        if (_isSaving) return;
        if (value != null)
        {
            _configService.Update(c => c.LastOpenedPresetName = value.Name);
        }
    }
}