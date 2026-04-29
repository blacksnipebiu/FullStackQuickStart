# FullStackQuickStart.Core — AGENTS.md

Logic layer. No UI dependencies. Models, ViewModels, Services, Helpers.

## WHERE TO LOOK

| Task | Location |
|------|----------|
| Preset model + enums | `Models/ProjectPreset.cs` (ProjectPreset, BackendType, DotnetRunMode, DotnetRuntimeIdentifier, FrontendPackageManager, FrontendType, EnvironmentVariable) |
| App config | `Models/AppConfig.cs` |
| Process tracking | `Models/ProcessInfo.cs` (ProcessType enum: Backend/Frontend/Publish/Build) |
| Toast data | `Models/ToastItem.cs` |
| JSON serialization | `Models/AppJsonSerializerContext.cs` |
| All commands + state | `ViewModels/MainViewModel.cs` |
| Process start/stop/publish/build/port check | `Services/ProcessService.cs` |
| Config save/load | `Services/ConfigService.cs` |
| Toast publish | `Services/NotificationService.cs` |
| Service interfaces | `Services/Abstractions/` (IProcessService, IConfigService, INotificationService, IFileDialogService, ILoggerService) |
| DI wiring | `Helpers/ServiceCollectionExtensions.cs` |

## CONVENTIONS

### ObservableObject attributes (MANDATORY)

Every property on ObservableObject subclasses needs both:
```csharp
[ObservableProperty]
[JsonPropertyName("camelCase")]
private Type _field = default;
```

### JSON enum serialization

All enums exposed in models must have:
```csharp
[JsonConverter(typeof(JsonStringEnumConverter))]
```

### Clone over manual copy

Use `ProjectPreset.Clone()` for edit-safe copying. When adding new properties to the model, update:
1. `Clone()` method in ProjectPreset
2. (Auto-propagated via Clone usage in MainViewModel.EditPreset)

### Process output encoding

See root AGENTS.md for the three-layer UTF-8 fix. Key: **NEVER** use `BeginOutputReadLine()`.

### Port check flow

`MainViewModel.EnsurePortAvailableAsync(port, label)` is called before all start operations. Uses `ProcessService.CheckPortOccupancyAsync` (netstat parsing) and `KillPortOccupantsAsync`.

### Service registration

Everything is Singleton. Add new services in `ServiceCollectionExtensions.AddApplicationServices()`.

## ANTI-PATTERNS

- **NEVER** skip `[JsonPropertyName]` — silent JSON failures
- **NEVER** use `BeginOutputReadLine()` — GBK encoding on Win
- **NEVER** duplicate Clone logic — always delegate to `ProjectPreset.Clone()`
