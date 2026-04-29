namespace FullStackQuickStart.Core.Models;

/// <summary>
/// 应用程序配置
/// </summary>
public class AppConfig
{
    /// <summary>
    /// 项目预设列表
    /// </summary>
    public List<ProjectPreset> Presets { get; set; } = new();

    /// <summary>
    /// 最后打开的预设名称
    /// </summary>
    public string? LastOpenedPresetName { get; set; }

    /// <summary>
    /// 是否使用深色模式
    /// </summary>
    public bool IsDarkMode { get; set; } = true;

    /// <summary>
    /// 窗口宽度
    /// </summary>
    public double WindowWidth { get; set; } = 1000;

    /// <summary>
    /// 窗口高度
    /// </summary>
    public double WindowHeight { get; set; } = 700;

    /// <summary>
    /// 默认包管理器
    /// </summary>
    public FrontendPackageManager DefaultPackageManager { get; set; } = FrontendPackageManager.Npm;

    /// <summary>
    /// 最近导出路径
    /// </summary>
    public string? LastExportPath { get; set; }
}