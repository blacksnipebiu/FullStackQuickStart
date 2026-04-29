# FullStackQuickStart

> .NET 10 + Avalonia 12 桌面应用，一键管理全栈项目的启动 / 停止 / 发布 / 构建。

## 功能

- **预设管理** — 新建、编辑、克隆、删除、JSON 导入导出，每个预设保存完整配置
- **前后端独立控制** — 后端 / 前端分别启动、停止，也可一键全部启动
- **dotnet 发布选项** — 自包含、单文件、AOT、裁剪、ReadyToRun、目标运行时等全面支持
- **前端包管理器** — npm / yarn / pnpm / bun，自动生成对应命令
- **端口占用检测** — 启动前自动检查端口，弹窗列出占用进程，确认后自动结束
- **实时日志面板** — 4 个 Tab（后端 / 前端 / 发布 / 构建），每条日志带时间戳
- **中文无乱码** — 三层 UTF-8 编码修复，Windows 控制台输出完美显示
- **语义色彩体系** — 启动（绿）、停止（红）、发布（橙）、次要操作（幽灵按钮）

## 技术栈

| 层级 | 技术 |
|------|------|
| UI | Avalonia 12 + Fluent Theme |
| MVVM | CommunityToolkit.Mvvm |
| DI | Microsoft.Extensions.DependencyInjection |
| 序列化 | System.Text.Json |
| 运行时 | .NET 10 |

## 快速开始

### 构建

```bash
dotnet build -c Release
```

### 运行

```bash
dotnet run --project FullStackQuickStart -c Release
```

### 重新构建（解决文件锁定）

```bash
taskkill /f /im FullStackQuickStart.exe
dotnet build -c Release
```

## 使用指南

### 1. 新建预设

点击标题栏「＋ 新建」，填写配置：

- **基础信息** — 预设名称、后端类型、项目路径、前端目录、包管理器
- **后端配置** — 运行模式（run / publish）、构建配置（Debug / Release）、HTTPS、端口
- **发布选项** — 自包含、单文件、AOT、裁剪、ReadyToRun、目标运行时（win/linux/osx）
- **前端配置** — Vue / React、自定义启动命令、构建命令
- **其他选项** — 启动时自动运行、自动打开浏览器

### 2. 启动项目

选择预设后，使用按钮控制：

| 按钮 | 颜色 | 作用 |
|------|------|------|
| ▶ 启动全部 | 绿色 | 同时启动前后端 |
| ■ 停止全部 | 红色 | 停止所有进程 |
| ▶ 启动后端 / 前端 | 绿色 | 单独启动 |
| ■ 停止后端 / 前端 | 红色 | 单独停止 |
| 发布 | 橙色 | dotnet publish |
| 构建 | 橙色 | 前端构建 |

启动前会自动检测端口占用，如被占用则弹窗确认是否结束。

### 3. 查看日志

底部日志面板提供 4 个 Tab：
- **后端** — .NET 进程输出
- **前端** — npm/yarn/pnpm/bun 输出
- **发布** — dotnet publish 输出
- **构建** — 前端构建输出

每个 Tab 有「清空」按钮。

### 4. 导入 / 导出

- **导出** — 选中预设 → 导出为 JSON 文件
- **导入** — 点击导入按钮 → 选择 JSON 文件 → 预设列表合并

### 5. 主题切换

标题栏最右侧 ☀/🌙 按钮切换深色 / 浅色模式。

## 项目结构

```
FullStackQuickStart/
├── FullStackQuickStart/              # UI 项目
│   ├── Views/                        # Avalonia 视图 (.axaml)
│   │   ├── MainWindow.axaml          # 主窗口布局
│   │   ├── TitleBar.axaml           # 标题栏 + 操作按钮
│   │   ├── PresetListPanel.axaml    # 左侧预设列表
│   │   ├── PresetDetailView.axaml   # 预设详情 + 控制按钮
│   │   ├── EditPresetDialog.axaml   # 预设编辑对话框
│   │   ├── LogPanel.axaml           # 日志面板 (TabControl)
│   │   └── ToastContainer.axaml     # 底部通知
│   ├── Services/
│   │   └── FileDialogService.cs     # 文件对话框实现
│   ├── Styles/AppStyles.axaml       # 全局样式
│   └── App.axaml.cs                 # 入口 + DI 注册
│
├── FullStackQuickStart.Core/        # 核心逻辑（无 UI 依赖）
│   ├── Models/
│   │   ├── ProjectPreset.cs         # 预设实体 (25+ 属性, 4 枚举)
│   │   ├── AppConfig.cs             # 应用配置
│   │   ├── ProcessInfo.cs           # 进程追踪
│   │   └── ToastItem.cs             # 通知数据
│   ├── ViewModels/
│   │   └── MainViewModel.cs         # 所有命令 + 状态
│   ├── Services/
│   │   ├── ProcessService.cs        # 进程管理 + 端口检测
│   │   ├── ConfigService.cs         # JSON 配置读写
│   │   ├── NotificationService.cs   # Toast 通知
│   │   └── Abstractions/            # 服务接口
│   └── Helpers/
│       └── ServiceCollectionExtensions.cs
│
├── AGENTS.md                         # AI 开发指引
├── todo.md                           # 开发任务清单
└── README.md
```

## 预设可配置属性

### 基础
| 属性 | 说明 |
|------|------|
| 预设名称 | 唯一标识 |
| 后端类型 | DotNet / Python / Go / NodeJs |
| 后端项目 | .csproj 文件路径 |
| 前端目录 | 前端项目根目录 |
| 包管理器 | npm / yarn / pnpm / bun |

### dotnet 配置
| 属性 | 说明 |
|------|------|
| 运行模式 | dotnet run 或 dotnet publish |
| 构建配置 | Debug / Release |
| HTTPS | 启用 SSL |
| Launch Profile | launchSettings.json 中的 profile 名 |
| 目标框架 | 如 net10.0 |
| 后端端口 | 默认 5000 |

### dotnet 发布选项
| 属性 | 说明 |
|------|------|
| 自包含部署 | 目标机无需安装 .NET |
| 单文件发布 | 打包为单个可执行文件 |
| 裁剪程序集 | 减小体积（可能影响反射） |
| Native AOT | 编译为原生代码 |
| ReadyToRun | 预编译加速启动 |
| 目标运行时 | win-x64, linux-x64 等 |
| 输出目录 | publish 输出路径 |
| 额外参数 | 自定义 MSBuild 属性 |

### 前端配置
| 属性 | 说明 |
|------|------|
| 前端类型 | Vue / React |
| 前端端口 | 默认 5173 |
| 自定义启动命令 | 留空自动生成 |
| 构建命令 | 留空使用默认 |

## 配置存储

- **路径**: `%APPDATA%\FullStackQuickStart\config.json`
- 所有预设数据保存在此 JSON 文件中

## 注意事项

- 所有服务均为 **Singleton**（桌面应用状态持久化）
- 进程输出使用 **UTF-8 流读取**，不使用 `BeginOutputReadLine()`
- 编辑预设使用 **Clone() 方法**，避免直接修改选中对象
- 模型属性必须同时标注 `[ObservableProperty]` 和 `[JsonPropertyName]`