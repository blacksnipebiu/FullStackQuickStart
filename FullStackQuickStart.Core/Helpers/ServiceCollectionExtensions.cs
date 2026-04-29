using Microsoft.Extensions.DependencyInjection;
using FullStackQuickStart.Core.Services;
using FullStackQuickStart.Core.Services.Abstractions;
using FullStackQuickStart.Core.ViewModels;

namespace FullStackQuickStart.Core.Helpers;

/// <summary>
/// 服务注册扩展方法
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// 注册应用程序所有服务
    /// </summary>
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // 注册日志服务
        services.AddSingleton<ILoggerService, LoggerService>();

        // 注册通知服务
        services.AddSingleton<INotificationService, NotificationService>();

        // 注册配置服务
        services.AddSingleton<IConfigService>(sp => new ConfigService(
            sp.GetRequiredService<ILoggerService>()));

        // 注册进程服务
        services.AddSingleton<IProcessService>(sp => new ProcessService(
            sp.GetRequiredService<ILoggerService>()));

        // 注册 ViewModels - Singleton 保留桌面应用状态
        services.AddSingleton<MainViewModel>(sp => new MainViewModel(
            sp.GetRequiredService<IConfigService>(),
            sp.GetRequiredService<INotificationService>(),
            sp.GetRequiredService<IProcessService>(),
            sp.GetRequiredService<IFileDialogService>()));

        return services;
    }
}
