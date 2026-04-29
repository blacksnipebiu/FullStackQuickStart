using System.Diagnostics;
using System.Text;
using FullStackQuickStart.Core.Models;
using FullStackQuickStart.Core.Services.Abstractions;

namespace FullStackQuickStart.Core.Services;

/// <summary>
/// 进程启动服务实现
/// </summary>
public class ProcessService : IProcessService, IDisposable
{
    private readonly ILoggerService _logger;
    private readonly List<ProcessInfo> _runningProcesses = new();
    private readonly object _lock = new();

    public IReadOnlyList<ProcessInfo> RunningProcesses
    {
        get
        {
            lock (_lock)
            {
                return _runningProcesses.AsReadOnly();
            }
        }
    }

    public event EventHandler<ProcessOutputEventArgs>? ProcessOutput;

    public ProcessService(ILoggerService logger)
    {
        _logger = logger;
    }

    public async Task<ProcessInfo?> StartBackendAsync(ProjectPreset preset)
    {
        if (string.IsNullOrEmpty(preset.DotnetProjectPath) || !File.Exists(preset.DotnetProjectPath))
        {
            _logger.Error($"项目文件不存在: {preset.DotnetProjectPath}");
            return null;
        }

        var projectDir = Path.GetDirectoryName(preset.DotnetProjectPath);
        if (string.IsNullOrEmpty(projectDir))
        {
            _logger.Error($"无法获取项目目录: {preset.DotnetProjectPath}");
            return null;
        }

        try
        {
            var startInfo = preset.DotnetRunMode == DotnetRunMode.Publish
                ? BuildPublishStartInfo(preset, projectDir)
                : BuildRunStartInfo(preset, projectDir);

            startInfo.Environment["DOTNET_NOLOGO"] = "true";

            // 添加用户自定义环境变量
            foreach (var env in preset.EnvironmentVariables)
            {
                startInfo.Environment[env.Key] = env.Value;
            }

            var process = new Process { StartInfo = startInfo };
            process.Start();

            ReadStreamUtf8(process, ProcessType.Backend);

            var processInfo = new ProcessInfo
            {
                ProcessId = process.Id,
                Name = preset.Name + " (Backend)",
                Type = ProcessType.Backend,
                StartTime = DateTime.Now,
                IsRunning = true
            };

            lock (_lock)
            {
                _runningProcesses.Add(processInfo);
            }

            _logger.Info($"启动后端进程: {preset.Name}, PID: {process.Id}");
            return processInfo;
        }
        catch (Exception ex)
        {
            _logger.Error($"启动后端进程失败: {ex.Message}");
            return null;
        }
    }

    public async Task<ProcessInfo?> StartFrontendAsync(ProjectPreset preset)
    {
        if (string.IsNullOrEmpty(preset.FrontendPath) || !Directory.Exists(preset.FrontendPath))
        {
            _logger.Error($"前端目录不存在: {preset.FrontendPath}");
            return null;
        }

        try
        {
            var arguments = BuildFrontendArguments(preset);

            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd",
                Arguments = $"/c chcp 65001 >nul && {arguments}",
                WorkingDirectory = preset.FrontendPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            var process = new Process { StartInfo = startInfo };
            process.Start();

            ReadStreamUtf8(process, ProcessType.Frontend);

            var processInfo = new ProcessInfo
            {
                ProcessId = process.Id,
                Name = preset.Name + " (Frontend)",
                Type = ProcessType.Frontend,
                StartTime = DateTime.Now,
                IsRunning = true
            };

            lock (_lock)
            {
                _runningProcesses.Add(processInfo);
            }

            _logger.Info($"启动前端进程: {preset.Name}, PID: {process.Id}");

            // 启动后自动打开浏览器
            if (preset.OpenBrowserOnStart)
            {
                try
                {
                    var scheme = "http";
                    var port = preset.FrontendPort;
                    _ = Task.Run(async () =>
                    {
                        await Task.Delay(2000);
                        OpenInBrowser($"{scheme}://localhost:{port}");
                    });
                }
                catch { }
            }

            return processInfo;
        }
        catch (Exception ex)
        {
            _logger.Error($"启动前端进程失败: {ex.Message}");
            return null;
        }
    }

    public async Task<ProcessInfo?> PublishBackendAsync(ProjectPreset preset)
    {
        if (string.IsNullOrEmpty(preset.DotnetProjectPath) || !File.Exists(preset.DotnetProjectPath))
        {
            _logger.Error($"项目文件不存在: {preset.DotnetProjectPath}");
            return null;
        }

        var projectDir = Path.GetDirectoryName(preset.DotnetProjectPath);
        if (string.IsNullOrEmpty(projectDir))
        {
            _logger.Error($"无法获取项目目录: {preset.DotnetProjectPath}");
            return null;
        }

        try
        {
            var startInfo = BuildPublishStartInfo(preset, projectDir);

            startInfo.Environment["DOTNET_NOLOGO"] = "true";

            foreach (var env in preset.EnvironmentVariables)
            {
                startInfo.Environment[env.Key] = env.Value;
            }

            var process = new Process { StartInfo = startInfo };
            process.Start();

            ReadStreamUtf8(process, ProcessType.Publish);

            var processInfo = new ProcessInfo
            {
                ProcessId = process.Id,
                Name = preset.Name + " (Publish)",
                Type = ProcessType.Publish,
                StartTime = DateTime.Now,
                IsRunning = true
            };

            lock (_lock)
            {
                _runningProcesses.Add(processInfo);
            }

            _logger.Info($"开始发布后端: {preset.Name}, PID: {process.Id}");
            return processInfo;
        }
        catch (Exception ex)
        {
            _logger.Error($"发布后端失败: {ex.Message}");
            return null;
        }
    }

    public async Task<ProcessInfo?> BuildFrontendAsync(ProjectPreset preset)
    {
        if (string.IsNullOrEmpty(preset.FrontendPath) || !Directory.Exists(preset.FrontendPath))
        {
            _logger.Error($"前端目录不存在: {preset.FrontendPath}");
            return null;
        }

        try
        {
            var buildCommand = GetFrontendBuildCommand(preset);

            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd",
                Arguments = $"/c chcp 65001 >nul && {buildCommand}",
                WorkingDirectory = preset.FrontendPath,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            var process = new Process { StartInfo = startInfo };
            process.Start();

            ReadStreamUtf8(process, ProcessType.Build);

            var processInfo = new ProcessInfo
            {
                ProcessId = process.Id,
                Name = preset.Name + " (Build)",
                Type = ProcessType.Build,
                StartTime = DateTime.Now,
                IsRunning = true
            };

            lock (_lock)
            {
                _runningProcesses.Add(processInfo);
            }

            _logger.Info($"开始构建前端: {preset.Name}, PID: {process.Id}");
            return processInfo;
        }
        catch (Exception ex)
        {
            _logger.Error($"构建前端失败: {ex.Message}");
            return null;
        }
    }

    public Task OpenInBrowserAsync(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            _logger.Error($"打开浏览器失败: {ex.Message}");
        }
        return Task.CompletedTask;
    }

    public async Task StopProcessAsync(ProcessInfo process)
    {
        try
        {
            var proc = Process.GetProcessById(process.ProcessId);
            proc.Kill(entireProcessTree: true);
            process.IsRunning = false;

            lock (_lock)
            {
                _runningProcesses.Remove(process);
            }

            _logger.Info($"停止进程: {process.Name}");
        }
        catch (Exception ex)
        {
            _logger.Warning($"停止进程失败: {ex.Message}");
        }

        await Task.CompletedTask;
    }

    public async Task StopAllAsync()
    {
        List<ProcessInfo> processesToStop;
        lock (_lock)
        {
            processesToStop = _runningProcesses.ToList();
        }

        foreach (var process in processesToStop)
        {
            await StopProcessAsync(process);
        }
    }

    /// <summary>
    /// 使用 UTF-8 编码读取进程输出流，解决中文乱码问题。
    /// 不使用 BeginOutputReadLine/BeginErrorReadLine（它们用 Encoding.Default 即 GBK 解码），
    /// 而是用手动创建的 StreamReader(BaseStream, UTF8) 后台读取。
    /// ReadLineAsync 返回 null 表示流结束，无需检查 EndOfStream。
    /// </summary>
    private void ReadStreamUtf8(Process process, ProcessType processType)
    {
        // stdout
        var stdoutReader = new StreamReader(process.StandardOutput.BaseStream, Encoding.UTF8);
        _ = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    var line = await stdoutReader.ReadLineAsync();
                    if (line == null) break;
                    OnProcessOutput(processType, line);
                }
            }
            catch { }
        });

        // stderr
        var stderrReader = new StreamReader(process.StandardError.BaseStream, Encoding.UTF8);
        _ = Task.Run(async () =>
        {
            try
            {
                while (true)
                {
                    var line = await stderrReader.ReadLineAsync();
                    if (line == null) break;
                    OnProcessOutput(processType, line);
                }
            }
            catch { }
        });
    }

    /// <summary>
    /// 构建 dotnet run 启动信息
    /// </summary>
    private ProcessStartInfo BuildRunStartInfo(ProjectPreset preset, string projectDir)
    {
        var args = new StringBuilder();
        args.Append("run");

        var scheme = preset.DotnetEnableSsl ? "https" : "http";
        args.Append($" --urls={scheme}://localhost:{preset.BackendPort}");
        args.Append($" --configuration {preset.BuildConfiguration}");

        if (!string.IsNullOrWhiteSpace(preset.DotnetLaunchProfile))
        {
            args.Append($" --launch-profile \"{preset.DotnetLaunchProfile}\"");
        }

        if (!string.IsNullOrWhiteSpace(preset.DotnetTargetFramework))
        {
            args.Append($" --framework {preset.DotnetTargetFramework}");
        }

        if (!string.IsNullOrWhiteSpace(preset.DotnetAdditionalArgs))
        {
            args.Append($" {preset.DotnetAdditionalArgs}");
        }

        return new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args.ToString(),
            WorkingDirectory = projectDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
    }

    /// <summary>
    /// 构建 dotnet publish 启动信息
    /// </summary>
    private ProcessStartInfo BuildPublishStartInfo(ProjectPreset preset, string projectDir)
    {
        var args = new StringBuilder();
        args.Append("publish");

        args.Append($" \"{preset.DotnetProjectPath}\"");
        args.Append($" --configuration {preset.BuildConfiguration}");

        if (preset.DotnetRuntimeIdentifier != DotnetRuntimeIdentifier.None)
        {
            args.Append($" --runtime {preset.RuntimeIdentifierArg}");
        }

        if (preset.DotnetSelfContained || preset.DotnetAot)
        {
            args.Append(" --self-contained true");
        }
        else
        {
            args.Append(" --self-contained false");
        }

        if (preset.DotnetSingleFile)
        {
            args.Append(" -p:PublishSingleFile=true");
        }

        if (preset.DotnetTrimmed && !preset.DotnetAot)
        {
            args.Append(" -p:PublishTrimmed=true");
        }

        if (preset.DotnetAot)
        {
            args.Append(" -p:PublishAot=true");
        }

        if (preset.DotnetReadyToRun)
        {
            args.Append(" -p:PublishReadyToRun=true");
        }

        if (!string.IsNullOrWhiteSpace(preset.DotnetTargetFramework))
        {
            args.Append($" --framework {preset.DotnetTargetFramework}");
        }

        if (!string.IsNullOrWhiteSpace(preset.DotnetPublishOutputPath))
        {
            args.Append($" --output \"{preset.DotnetPublishOutputPath}\"");
        }

        if (!string.IsNullOrWhiteSpace(preset.DotnetAdditionalArgs))
        {
            args.Append($" {preset.DotnetAdditionalArgs}");
        }

        return new ProcessStartInfo
        {
            FileName = "dotnet",
            Arguments = args.ToString(),
            WorkingDirectory = projectDir,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            CreateNoWindow = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
    }

    /// <summary>
    /// 构建前端启动命令参数
    /// </summary>
    private static string BuildFrontendArguments(ProjectPreset preset)
    {
        if (!string.IsNullOrWhiteSpace(preset.FrontendCustomStartCommand))
        {
            return preset.FrontendCustomStartCommand;
        }

        var pm = preset.FrontendPackageManager;
        return (preset.FrontendType, pm) switch
        {
            (FrontendType.Vue, FrontendPackageManager.Npm) => $"npm run dev -- --port {preset.FrontendPort}",
            (FrontendType.Vue, FrontendPackageManager.Yarn) => $"yarn dev --port {preset.FrontendPort}",
            (FrontendType.Vue, FrontendPackageManager.Pnpm) => $"pnpm dev --port {preset.FrontendPort}",
            (FrontendType.Vue, FrontendPackageManager.Bun) => $"bun run dev --port {preset.FrontendPort}",

            (FrontendType.React, FrontendPackageManager.Npm) => $"npm start",
            (FrontendType.React, FrontendPackageManager.Yarn) => $"yarn start",
            (FrontendType.React, FrontendPackageManager.Pnpm) => $"pnpm start",
            (FrontendType.React, FrontendPackageManager.Bun) => $"bun start",

            _ => $"npm run dev -- --port {preset.FrontendPort}"
        };
    }

    /// <summary>
    /// 获取前端构建命令
    /// </summary>
    private static string GetFrontendBuildCommand(ProjectPreset preset)
    {
        if (!string.IsNullOrWhiteSpace(preset.FrontendBuildCommand))
        {
            return preset.FrontendBuildCommand;
        }

        return preset.FrontendPackageManager switch
        {
            FrontendPackageManager.Yarn => "yarn build",
            FrontendPackageManager.Pnpm => "pnpm build",
            FrontendPackageManager.Bun => "bun run build",
            _ => "npm run build"
        };
    }

    private void OnProcessOutput(ProcessType type, string? data)
    {
        if (string.IsNullOrEmpty(data)) return;

        ProcessOutput?.Invoke(this, new ProcessOutputEventArgs
        {
            ProcessType = type,
            Line = data,
            Timestamp = DateTime.Now
        });
    }

    private static void OpenInBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch { }
    }

    public async Task<PortOccupancyInfo> CheckPortOccupancyAsync(int port)
    {
        var info = new PortOccupancyInfo { Port = port };

        try
        {
            // 使用 netstat 查找端口占用
            var startInfo = new ProcessStartInfo
            {
                FileName = "cmd",
                Arguments = $"/c chcp 65001 >nul && netstat -ano | findstr :{port} | findstr LISTENING",
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using var process = Process.Start(startInfo);
            if (process == null) return info;

            var reader = new StreamReader(process.StandardOutput.BaseStream, Encoding.UTF8);
            var output = await reader.ReadToEndAsync();
            await process.WaitForExitAsync();

            if (string.IsNullOrWhiteSpace(output)) return info;

            // 解析 netstat 输出，提取 PID
            var pidSet = new HashSet<int>();
            foreach (var line in output.Split('\n', StringSplitOptions.RemoveEmptyEntries))
            {
                var parts = line.Trim().Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 5 && int.TryParse(parts[^1], out var pid))
                {
                    pidSet.Add(pid);
                }
            }

            if (pidSet.Count == 0) return info;

            info.IsOccupied = true;
            info.ProcessIds = pidSet.ToList();

            // 获取进程名称
            foreach (var pid in pidSet)
            {
                try
                {
                    var proc = Process.GetProcessById(pid);
                    info.ProcessNames.Add($"{proc.ProcessName} (PID: {pid})");
                }
                catch
                {
                    info.ProcessNames.Add($"未知进程 (PID: {pid})");
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Warning($"检查端口 {port} 占用失败: {ex.Message}");
        }

        return info;
    }

    public async Task<bool> KillPortOccupantsAsync(int port)
    {
        try
        {
            var info = await CheckPortOccupancyAsync(port);
            if (!info.IsOccupied) return true;

            foreach (var pid in info.ProcessIds)
            {
                try
                {
                    var proc = Process.GetProcessById(pid);
                    proc.Kill(entireProcessTree: true);
                    _logger.Info($"已杀死占用端口 {port} 的进程: PID {pid}");
                }
                catch (Exception ex)
                {
                    _logger.Warning($"杀死进程 PID {pid} 失败: {ex.Message}");
                    return false;
                }
            }

            return true;
        }
        catch (Exception ex)
        {
            _logger.Error($"杀死端口 {port} 占用进程失败: {ex.Message}");
            return false;
        }
    }

    public void Dispose()
    {
        StopAllAsync().Wait();
    }
}