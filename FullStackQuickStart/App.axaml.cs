using System;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FullStackQuickStart.Core.Helpers;
using FullStackQuickStart.Core.Services.Abstractions;
using FullStackQuickStart.Core.ViewModels;
using FullStackQuickStart.Services;
using FullStackQuickStart.Views;
using Microsoft.Extensions.DependencyInjection;

namespace FullStackQuickStart;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;
    private MainWindow? _mainWindow;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // 配置依赖注入
        var services = new ServiceCollection();
        
        // 注册文件对话框服务（需要 TopLevel 访问）
        services.AddSingleton<IFileDialogService>(sp => new FileDialogService(() => _mainWindow));
        
        services.AddApplicationServices();
        _serviceProvider = services.BuildServiceProvider();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var mainViewModel = _serviceProvider.GetRequiredService<MainViewModel>();
            
            _mainWindow = new MainWindow
            {
                DataContext = mainViewModel
            };
            
            desktop.MainWindow = _mainWindow;

            desktop.Exit += OnExit;
        }

        base.OnFrameworkInitializationCompleted();
    }

    private void OnExit(object? sender, ControlledApplicationLifetimeExitEventArgs e)
    {
        // 清理资源
        _serviceProvider?.Dispose();
    }
}

// Program entry point
public class Program
{
    public static void Main(string[] args)
    {
        // 设置控制台编码为 UTF-8，防止子进程输出中文乱码
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        BuildAvaloniaApp()
            .StartWithClassicDesktopLifetime(args);
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}
