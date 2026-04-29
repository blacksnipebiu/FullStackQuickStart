# FullStackQuickStart.Views — AGENTS.md

Avalonia 12 UI layer. `.axaml` files with code-behind.

## WHERE TO LOOK

| View | Purpose |
|------|---------|
| `MainWindow.axaml` | Root layout: titlebar / sidebar / detail / log / edit-dialog / toasts |
| `TitleBar.axaml` | Logo, app name, preset management buttons (create/edit/clone/delete/import/export/theme) |
| `PresetListPanel.axaml` | Left sidebar: ListBox with status indicators + type tags + dotnet property badges |
| `PresetDetailView.axaml` | Selected preset detail: semantic buttons (success/danger/warning/ghost), tags, ports, paths |
| `EditPresetDialog.axaml` | Modal dialog: 5 card sections (基础/后端配置/发布选项/前端配置/其他) |
| `LogPanel.axaml` | TabControl: 4 tabs (后端/前端/发布/构建) each with clear button |
| `ToastContainer.axaml` | Bottom-center auto-dismissing toast notifications |

## UI STYLE CLASSES

Defined in `Styles/AppStyles.axaml`:

| Class | Use |
|-------|-----|
| `Button.primary` | Main action (save) — accent color, bold |
| `Button.success` | Start/launch — green (#2E7D32), bold |
| `Button.danger` | Stop/delete — red (#C62828), bold |
| `Button.warning` | Build/publish — orange (#E65100) |
| `Button.ghost` | Secondary — transparent, bordered, hover-fill |
| `Button.small` | Compact — 8,4 padding, 12px font |
| `Border.card` | Content panel — 16px padding, rounded, subtle border |
| `Border.card-compact` | Compact panel — 12px padding |
| `Ellipse.status-running` | Green dot — 8x8 |
| `Ellipse.status-stopped` | Gray dot — 8x8 |
| `TextBlock.muted` | Gray small text for secondary info |
| `TextBox.log` | Monospace, transparent bg, no border, read-only |

## CONVENTIONS

### DataContext binding

Views bind to MainViewModel via `$parent[Window].DataContext` for commands:
```xml
<Button Command="{Binding $parent[Window].DataContext.StartBackendCommand}" />
```

PresetDetailView binds directly to `ProjectPreset` (x:DataType="models:ProjectPreset").

### EditDialog structure

Uses `Border.card-compact` wrappers with colored section headers (`TextBlock.h3`) to group fields:
- Blue (#1565C0) → 后端配置
- Orange (#E65100) → 发布选项
- Cyan (#00897B) → 前端配置
- Gray (#546E7A) → 其他选项

### Status indicators

Each process state has a visible colored dot:
```xml
<Ellipse Classes="status-running" IsVisible="{Binding IsBackendRunning}" />
<Ellipse Classes="status-stopped" IsVisible="{Binding IsBackendRunning, Converter={x:Static BoolConverters.Not}}" />
```

### LogPanel TabControl

Uses `TabControl.SelectedIndex="{Binding ActiveLogTab}"` to switch between 4 log types. Each TabItem contains a clear button + ScrollViewer with monospace TextBox.
