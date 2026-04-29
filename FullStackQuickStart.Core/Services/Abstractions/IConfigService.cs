using FullStackQuickStart.Core.Models;

namespace FullStackQuickStart.Core.Services.Abstractions;

/// <summary>
/// 配置服务接口
/// </summary>
public interface IConfigService
{
    /// <summary>
    /// 当前配置实例
    /// </summary>
    AppConfig Current { get; }

    /// <summary>
    /// 保存当前配置到文件
    /// </summary>
    void Save();

    /// <summary>
    /// 修改配置并自动保存
    /// </summary>
    void Update(Action<AppConfig> modifier);

    /// <summary>
    /// 从文件重新加载配置
    /// </summary>
    void Reload();
}
