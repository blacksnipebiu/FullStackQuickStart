using System.Collections.ObjectModel;
using System.Text.Json.Serialization;
using CommunityToolkit.Mvvm.ComponentModel;

namespace FullStackQuickStart.Core.Models;

/// <summary>
/// 前端类型
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FrontendType
{
    Vue,
    React
}

/// <summary>
/// 后端类型
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum BackendType
{
    DotNet,
    Python,
    Go,
    NodeJs
}

/// <summary>
/// dotnet 运行模式
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DotnetRunMode
{
    Run,
    Publish
}

/// <summary>
/// dotnet 目标运行时标识
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DotnetRuntimeIdentifier
{
    None,
    WinX64,
    WinX86,
    WinArm64,
    LinuxX64,
    LinuxArm64,
    OsxX64,
    OsxArm64
}

/// <summary>
/// 前端包管理器
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum FrontendPackageManager
{
    Npm,
    Yarn,
    Pnpm,
    Bun
}

/// <summary>
/// 项目预设配置
/// </summary>
public partial class ProjectPreset : ObservableObject
{
    // === 基础信息 ===

    [ObservableProperty]
    [JsonPropertyName("name")]
    private string _name = "";

    [ObservableProperty]
    [JsonPropertyName("dotnetProjectPath")]
    private string _dotnetProjectPath = "";

    [ObservableProperty]
    [JsonPropertyName("frontendPath")]
    private string _frontendPath = "";

    [ObservableProperty]
    [JsonPropertyName("backendType")]
    private BackendType _backendType = BackendType.DotNet;

    [ObservableProperty]
    [JsonPropertyName("frontendType")]
    private FrontendType _frontendType = FrontendType.Vue;

    [ObservableProperty]
    [JsonPropertyName("frontendPackageManager")]
    private FrontendPackageManager _frontendPackageManager = FrontendPackageManager.Npm;

    // === 端口 ===

    [ObservableProperty]
    [JsonPropertyName("backendPort")]
    private int _backendPort = 5000;

    [ObservableProperty]
    [JsonPropertyName("frontendPort")]
    private int _frontendPort = 5173;

    // === dotnet 配置 ===

    [ObservableProperty]
    [JsonPropertyName("dotnetRunMode")]
    private DotnetRunMode _dotnetRunMode = DotnetRunMode.Run;

    [ObservableProperty]
    [JsonPropertyName("buildConfiguration")]
    private string _buildConfiguration = "Debug";

    [ObservableProperty]
    [JsonPropertyName("dotnetEnableSsl")]
    private bool _dotnetEnableSsl = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetLaunchProfile")]
    private string _dotnetLaunchProfile = "";

    [ObservableProperty]
    [JsonPropertyName("dotnetTargetFramework")]
    private string _dotnetTargetFramework = "";

    // === dotnet 发布选项 ===

    [ObservableProperty]
    [JsonPropertyName("dotnetSelfContained")]
    private bool _dotnetSelfContained = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetSingleFile")]
    private bool _dotnetSingleFile = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetTrimmed")]
    private bool _dotnetTrimmed = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetAot")]
    private bool _dotnetAot = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetReadyToRun")]
    private bool _dotnetReadyToRun = false;

    [ObservableProperty]
    [JsonPropertyName("dotnetRuntimeIdentifier")]
    private DotnetRuntimeIdentifier _dotnetRuntimeIdentifier = DotnetRuntimeIdentifier.None;

    [ObservableProperty]
    [JsonPropertyName("dotnetPublishOutputPath")]
    private string _dotnetPublishOutputPath = "";

    [ObservableProperty]
    [JsonPropertyName("dotnetAdditionalArgs")]
    private string _dotnetAdditionalArgs = "";

    // === 前端配置 ===

    [ObservableProperty]
    [JsonPropertyName("frontendCustomStartCommand")]
    private string _frontendCustomStartCommand = "";

    [ObservableProperty]
    [JsonPropertyName("frontendBuildCommand")]
    private string _frontendBuildCommand = "";

    // === 其他选项 ===

    [ObservableProperty]
    [JsonPropertyName("environmentVariables")]
    private ObservableCollection<EnvironmentVariable> _environmentVariables = new();

    [ObservableProperty]
    [JsonPropertyName("autoStartOnLaunch")]
    private bool _autoStartOnLaunch = false;

    [ObservableProperty]
    [JsonPropertyName("openBrowserOnStart")]
    private bool _openBrowserOnStart = false;

    // === 辅助属性 ===

    /// <summary>
    /// 获取运行时标识的命令行参数值（如 win-x64）
    /// </summary>
    [JsonIgnore]
    public string RuntimeIdentifierArg => DotnetRuntimeIdentifier switch
    {
        DotnetRuntimeIdentifier.WinX64 => "win-x64",
        DotnetRuntimeIdentifier.WinX86 => "win-x86",
        DotnetRuntimeIdentifier.WinArm64 => "win-arm64",
        DotnetRuntimeIdentifier.LinuxX64 => "linux-x64",
        DotnetRuntimeIdentifier.LinuxArm64 => "linux-arm64",
        DotnetRuntimeIdentifier.OsxX64 => "osx-x64",
        DotnetRuntimeIdentifier.OsxArm64 => "osx-arm64",
        _ => ""
    };

    /// <summary>
    /// 克隆当前预设
    /// </summary>
    public ProjectPreset Clone()
    {
        return new ProjectPreset
        {
            Name = Name,
            DotnetProjectPath = DotnetProjectPath,
            FrontendPath = FrontendPath,
            BackendType = BackendType,
            FrontendType = FrontendType,
            FrontendPackageManager = FrontendPackageManager,
            BackendPort = BackendPort,
            FrontendPort = FrontendPort,
            DotnetRunMode = DotnetRunMode,
            BuildConfiguration = BuildConfiguration,
            DotnetEnableSsl = DotnetEnableSsl,
            DotnetLaunchProfile = DotnetLaunchProfile,
            DotnetTargetFramework = DotnetTargetFramework,
            DotnetSelfContained = DotnetSelfContained,
            DotnetSingleFile = DotnetSingleFile,
            DotnetTrimmed = DotnetTrimmed,
            DotnetAot = DotnetAot,
            DotnetReadyToRun = DotnetReadyToRun,
            DotnetRuntimeIdentifier = DotnetRuntimeIdentifier,
            DotnetPublishOutputPath = DotnetPublishOutputPath,
            DotnetAdditionalArgs = DotnetAdditionalArgs,
            FrontendCustomStartCommand = FrontendCustomStartCommand,
            FrontendBuildCommand = FrontendBuildCommand,
            AutoStartOnLaunch = AutoStartOnLaunch,
            OpenBrowserOnStart = OpenBrowserOnStart,
            EnvironmentVariables = new ObservableCollection<EnvironmentVariable>(
                EnvironmentVariables.Select(ev => new EnvironmentVariable { Key = ev.Key, Value = ev.Value }))
        };
    }
}

/// <summary>
/// 环境变量项
/// </summary>
public partial class EnvironmentVariable : ObservableObject
{
    [ObservableProperty]
    [JsonPropertyName("key")]
    private string _key = "";

    [ObservableProperty]
    [JsonPropertyName("value")]
    private string _value = "";
}