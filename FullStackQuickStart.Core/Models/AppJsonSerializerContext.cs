using System.Collections.ObjectModel;
using System.Text.Json.Serialization;

namespace FullStackQuickStart.Core.Models;

/// <summary>
/// AOT 安全的 JSON 序列化上下文
/// </summary>
[JsonSerializable(typeof(AppConfig))]
[JsonSerializable(typeof(ProjectPreset))]
[JsonSerializable(typeof(List<ProjectPreset>))]
[JsonSerializable(typeof(EnvironmentVariable))]
[JsonSerializable(typeof(List<EnvironmentVariable>))]
[JsonSerializable(typeof(ObservableCollection<EnvironmentVariable>))]
[JsonSerializable(typeof(FrontendType))]
[JsonSerializable(typeof(BackendType))]
[JsonSerializable(typeof(DotnetRunMode))]
[JsonSerializable(typeof(DotnetRuntimeIdentifier))]
[JsonSerializable(typeof(FrontendPackageManager))]
public partial class AppJsonSerializerContext : JsonSerializerContext
{
}