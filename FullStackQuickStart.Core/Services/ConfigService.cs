using System.Text.Json;
using FullStackQuickStart.Core.Models;
using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Core.Services;

/// <summary>
/// 配置服务实现
/// </summary>
public class ConfigService : IConfigService
{
    private readonly ILoggerService _logger;
    private readonly string _configPath;
    private AppConfig _current;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true
    };

    public ConfigService(ILoggerService logger)
    {
        _logger = logger;
        _configPath = GetConfigPath();
        _current = LoadFromFile();
    }

    public AppConfig Current => _current;

    public void Save()
    {
        SaveToFile(_current);
    }

    public void Update(Action<AppConfig> modifier)
    {
        try
        {
            modifier(_current);
            Save();
        }
        catch (Exception ex)
        {
            _logger.Error("更新配置失败", ex);
            throw;
        }
    }

    public void Reload()
    {
        _current = LoadFromFile();
    }

    private static string GetConfigPath()
    {
        var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
        var appDir = Path.Combine(appData, "FullStackQuickStart");
        Directory.CreateDirectory(appDir);
        return Path.Combine(appDir, "config.json");
    }

    private AppConfig LoadFromFile()
    {
        try
        {
            if (File.Exists(_configPath))
            {
                var json = File.ReadAllText(_configPath);
                _logger.Debug($"加载配置: {json}");
                return JsonSerializer.Deserialize<AppConfig>(json, JsonOptions) ?? new AppConfig();
            }
        }
        catch (Exception ex)
        {
            _logger.Error("加载配置文件失败，使用默认配置", ex);
        }

        return new AppConfig();
    }

    private void SaveToFile(AppConfig config)
    {
        try
        {
            var json = JsonSerializer.Serialize(config, JsonOptions);
            _logger.Debug($"保存配置: {json}");
            
            // 确保目录存在
            var dir = Path.GetDirectoryName(_configPath);
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            
            File.WriteAllText(_configPath, json);
        }
        catch (Exception ex)
        {
            _logger.Error("保存配置文件失败", ex);
            throw;
        }
    }
}
