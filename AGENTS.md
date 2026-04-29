# FullStackQuickStart - AGENTS.md

.NET 10 Avalonia desktop app — launch/debug dotnet+vue/react full-stack projects with unified preset management.

## Build

```bash
dotnet build -c Release
dotnet run --project FullStackQuickStart -c Release
taskkill /f /im FullStackQuickStart.exe  # kill before rebuild (file lock)
```

## Structure

```
FullStackQuickStart/
├── FullStackQuickStart/              # UI project (Avalonia 12)
│   ├── Views/                        # .axaml + code-behind
│   │   ├── MainWindow                # Root layout: titlebar | sidebar | detail | log
│   │   ├── TitleBar                  # Preset CRUD, import/export, theme toggle
│   │   ├── PresetListPanel           # Left sidebar: preset list with status indicators
│   │   ├── PresetDetailView          # Selected preset: actions + info + tags
│   │   ├── EditPresetDialog          # Modal overlay: 5-section form with cards
│   │   ├── LogPanel                  # TabControl: 后端/前端/发布/构建
│   │   └── ToastContainer            # Bottom-center toast notifications
│   ├── Services/FileDialogService    # IFileDialogService impl (OpenFile/OpenFolder/SaveFile/ShowConfirmation)
│   ├── Styles/AppStyles.axaml        # Global styles: semantic buttons, cards, status indicators
│   └── App.axaml.cs                  # DI setup, Program.Main, UTF-8 console fix
│
└── FullStackQuickStart.Core/         # Logic project (no UI deps)
    ├── Models/
    │   ├── ProjectPreset.cs          # Preset entity (ObservableObject, 25+ props, Clone())
    │   ├── AppConfig.cs              # Root config (Presets list, window size, theme, defaults)
    │   ├── ProcessInfo.cs            # Running process tracking (PID, type, runtime)
    │   └── ToastItem.cs              # Auto-dismissing notification
    ├── ViewModels/MainViewModel.cs   # All commands + state (~630 lines)
    ├── Services/
    │   ├── ProcessService.cs         # Process start/stop, port check, publish, build, browser
    │   ├── ConfigService.cs          # JSON save/load to %APPDATA%
    │   ├── NotificationService.cs    # Toast event publisher
    │   ├── LoggerService.cs          # File logger
    │   └── Abstractions/             # Service interfaces
    └── Helpers/ServiceCollectionExtensions.cs  # DI registration (all Singletons)
```

## WHERE TO LOOK

| Task | Location |
|------|----------|
| Add a new preset property | `ProjectPreset.cs` → `MainViewModel.cs` (Clone/EditPreset) → `EditPresetDialog.axaml` (UI) → `PresetDetailView.axaml` (display) |
| Add a dotnet CLI option | `ProcessService.cs` → `BuildRunStartInfo` or `BuildPublishStartInfo` → `ProjectPreset.cs` (property) |
| Change button styling | `AppStyles.axaml` (define class) → use `Classes="success|danger|warning|ghost|primary|small"` in .axaml |
| Add a new command | `MainViewModel.cs` ([RelayCommand] method) → bind in .axaml |
| Change process startup logic | `ProcessService.cs` (StartBackend/StartFrontend/Publish/Build) |
| Add a confirmation dialog | Implement in `FileDialogService.ShowConfirmationAsync()` |
| Port availability check | `ProcessService.CheckPortOccupancyAsync` → called in `MainViewModel.EnsurePortAvailableAsync` before start |

## ARCHITECTURE

- **MVVM**: CommunityToolkit.Mvvm source generators (`[ObservableProperty]`, `[RelayCommand]`)
- **DI**: `Microsoft.Extensions.DependencyInjection` — ALL services/ViewModels are **Singleton**
- **Serialization**: `System.Text.Json` with camelCase policy + `[JsonPropertyName]` on ObservableObject fields

## CONVENTIONS

### ObservableObject + JSON (MANDATORY)

Every property on an ObservableObject subclass MUST carry BOTH attributes:
```csharp
[ObservableProperty]
[JsonPropertyName("camelCaseName")]
private string _camelCaseName = "";
```

Enums on models MUST use `[JsonConverter(typeof(JsonStringEnumConverter))]`.

### Edit/Save Pattern

Use `ProjectPreset.Clone()` (not manual property copy). Clone creates deep copy including nested collections:
```csharp
_originalPreset = SelectedPreset;
EditingPreset = SelectedPreset.Clone();
```

### Process Start Flow

Before ANY start, `MainViewModel.EnsurePortAvailableAsync(port, label)` checks port occupancy → shows confirmation dialog listing PIDs → kills on confirm → proceeds on success. Cancels if user declines or kill fails.

### Process output encoding (CRITICAL)

Windows defaults to GBK code page. Use **three-layer fix**:
1. `ProcessStartInfo.StandardOutputEncoding = Encoding.UTF8` (dotnet processes)
2. `cmd /c chcp 65001 >nul && {command}` (frontend via cmd)
3. Manual `StreamReader(process.StandardOutput.BaseStream, Encoding.UTF8)` + `ReadLineAsync()` for fallback

Never use `BeginOutputReadLine()` — it decodes with `Encoding.Default` (GBK on Chinese Windows).

### UI Style Classes

| Class | Use |
|-------|-----|
| `primary` | Main action (save, create) — accent color |
| `success` | Start/launch actions — green |
| `danger` | Stop/delete actions — red |
| `warning` | Build/publish actions — orange |
| `ghost` | Secondary actions — transparent with border |
| `small` | Compact buttons (8,4 padding) |
| `card` | Content container (16px padding, rounded) |
| `card-compact` | Compact container (12px padding) |

### Status indicators

```xml
<Ellipse Classes="status-running" />  <!-- green circle, 8x8 -->
<Ellipse Classes="status-stopped" />  <!-- gray circle, 8x8 -->
```

## ANTI-PATTERNS (THIS PROJECT)

- **NEVER** skip `[JsonPropertyName]` on ObservableObject fields — causes silent JSON deserialization failures
- **NEVER** use `BeginOutputReadLine()` for process output — causes Chinese garbled text on Windows
- **NEVER** hardcode preset property copy in `EditPreset()` — use `SelectedPreset.Clone()`
- **NEVER** create redundant services — everything is Singleton, no transient/scoped needed
- **NEVER** use `Process.Start` for browser without `UseShellExecute = true`
- **NEVER** call `background_output` before receiving `<system-reminder>` notification
