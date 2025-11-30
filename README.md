# 🔷 TooltipApp

A high-performance, customizable tooltip system for AutoHotkey with NerdFont support, animations, and multi-monitor capabilities.

## ✨ Features

- 🎨 **Fully Customizable**: Control every aspect of appearance and behavior
- 🔤 **NerdFont Icons**: Full support for NerdFont glyphs and emojis
- 🎬 **Smooth Animations**: Fade and slide effects with easing functions
- 🖥️ **Multi-Monitor**: DPI-aware positioning across multiple displays
- 📐 **Flexible Layouts**: Grid and list modes with custom columns
- ⚡ **High Performance**: <50ms command processing via Named Pipes
- 🪟 **Multi-Window**: Display multiple independent tooltips simultaneously

## 🚀 Quick Start

### 1. Build & Run

```bash
dotnet build
bin\Debug\net9.0-windows\TooltipApp.exe
```

The app runs in the background, listening on `\\.\pipe\TooltipPipe`.

### 2. Send a Command (AutoHotkey)

```ahk
json := '{"show": true, "title": "Hello", "content": "World!"}'
pipe := FileOpen("\\.\pipe\TooltipPipe", "w", "UTF-8")
pipe.Write(json)
pipe.Close()
```

## 📖 Documentation

**Complete API Reference:** [Tooltip_Api_Protocol.md](Tooltip_Api_Protocol.md)

The protocol documentation includes:
- Full JSON schema
- All configuration options
- NerdFont integration guide
- Animation examples
- Multi-monitor setup
- AutoHotkey integration patterns

## 🎯 Examples

### Simple Notification

```json
{
  "show": true,
  "title": "Task Complete",
  "content": "Pomodoro finished!",
  "timeout_ms": 3000
}
```

### Which-Key Style Menu

```json
{
  "show": true,
  "title": "Leader Keys",
  "items": [
    {"key": "f", "description": "Find file"},
    {"key": "g", "description": "Git status"}
  ],
  "position": {"anchor": "center"},
  "timeout_ms": 0
}
```

### NerdFont Icons

```ahk
; AutoHotkey with NerdFont icons
Icons := {
    file: Chr(0xF15B),      ; 
    git: Chr(0xF1D3)        ; 
}

json := Format('
(
{
    "show": true,
    "items": [
        {"key": "{1}", "description": "Open file"},
        {"key": "{2}", "description": "Git status"}
    ],
    "style": {
        "font_family": "JetBrainsMono Nerd Font"
    }
}
)', Icons.file, Icons.git)
```

## 🧪 Testing

Run the test scripts to see all features in action:

```bash
# Position tests
.\test\Test_Positions.ahk

# Animation tests
.\test\Test_Animations.ahk

# Item rendering tests
.\test\Test_Items.ahk

# NerdFont icons test
.\test\Test_NerdFonts.ahk
```

## 🏗️ Architecture

```
┌─────────────────┐
│  AutoHotkey     │
│  Script         │
└────────┬────────┘
         │ JSON via Named Pipe
         │ (\\.\pipe\TooltipPipe)
         ▼
┌─────────────────┐
│  TooltipApp.exe │
│  (WPF/.NET 9)   │
├─────────────────┤
│ • CommandProcessor
│ • WindowManager
│ • AnimationService
│ • PositionCalculator
└─────────────────┘
```

## 🛠️ Tech Stack

- **.NET 9.0** - Modern C# with latest features
- **WPF** - Rich UI framework
- **Named Pipes** - Fast IPC (<1ms latency)
- **System.Text.Json** - High-performance JSON parsing
- **Serilog** - Structured logging

## 📋 Requirements

- Windows 10/11
- .NET 9.0 Runtime
- AutoHotkey v2.0+ (for client scripts)
- Optional: NerdFont installed for icon support

## 🎨 NerdFont Setup

1. Download a NerdFont: https://www.nerdfonts.com/
2. Install (recommended: **JetBrainsMono Nerd Font** or **FiraCode Nerd Font**)
3. Use in JSON: `"font_family": "JetBrainsMono Nerd Font"`
4. Use Unicode in AHK: `Chr(0xF15B)` for icons

## 📊 Performance

- **Cold start:** <500ms
- **Command processing:** <50ms (p95)
- **Memory usage:** <50MB steady state
- **Animation frame rate:** 60 FPS

## 🐛 Debugging

Check `bin\Debug\net9.0-windows\debug.log` for detailed logs:

```
[2025-11-29 21:00:00.123] [Information] TooltipApp started
[2025-11-29 21:00:00.456] [Debug] Listener 0 received command
[2025-11-29 21:00:00.478] [Information] Command processed: ID=main, Show=True
```

## 📝 License

MIT License - See LICENSE file for details

## 🤝 Contributing

Contributions welcome! Please read [Tooltip_Api_Protocol.md](Tooltip_Api_Protocol.md) to understand the API design philosophy.

---

**Made with ❤️ for the AutoHotkey community**