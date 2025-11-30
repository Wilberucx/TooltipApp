# TooltipApp API Protocol Documentation

**Version:** 2.1  
**Target Framework:** .NET 9.0  
**Last Updated:** 2025-11-29

---

## Table of Contents

1. [Overview](#overview)
2. [Quick Start](#quick-start)
3. [Communication Protocol](#communication-protocol)
4. [Core Models](#core-models)
5. [Configuration Objects](#configuration-objects)
6. [Advanced Features](#advanced-features)
7. [AutoHotkey Integration](#autohotkey-integration)
8. [Examples](#examples)

---

## Overview

TooltipApp is a high-performance WPF application that provides dynamic, customizable UI overlays for AutoHotkey scripts via Named Pipes.

### Key Features

- ✅ **Zero Restrictions**: Accept ANY combination of properties
- ✅ **Multi-Window**: Multiple independent tooltips with unique IDs
- ✅ **Multi-Monitor**: Position tooltips on specific monitors with DPI awareness
- ✅ **Animations**: Fade and slide animations with easing functions
- ✅ **NerdFont Icons**: Full support for NerdFont glyphs and emojis
- ✅ **Grid/List Layouts**: Flexible item arrangement
- ✅ **Custom Styling**: Complete control over colors, fonts, spacing
- ✅ **Future-Proof**: New C# features automatically available in AHK

---

## Quick Start

### 1. Start the Application

```bash
TooltipApp.exe
```

The app runs in the background, listening on `\\.\pipe\TooltipPipe`.

### 2. Send a Command (AutoHotkey)

```ahk
json := '{"show": true, "title": "Hello", "content": "World!"}'
pipe := FileOpen("\\.\pipe\TooltipPipe", "w", "UTF-8")
pipe.Write(json)
pipe.Close()
```

### 3. Hide the Tooltip

```ahk
json := '{"show": false}'
pipe := FileOpen("\\.\pipe\TooltipPipe", "w", "UTF-8")
pipe.Write(json)
pipe.Close()
```

---

## Communication Protocol

### Named Pipe

- **Pipe Name:** `\\.\pipe\TooltipPipe`
- **Direction:** One-way (Client → Server)
- **Format:** JSON (UTF-8)
- **Mode:** Fire-and-forget (no response)

### Minimal Command

```json
{
  "show": true
}
```

### Full Command Example

```json
{
  "show": true,
  "id": "main",
  "title": "Leader Menu",
  "timeout_ms": 0,
  "items": [
    {"key": "f", "description": "Find file"},
    {"key": "g", "description": "Git status", "color": "#7aa2f7"}
  ],
  "navigation": ["ESC: Exit", "BACKSPACE: Back"],
  "layout": {
    "mode": "grid",
    "columns": 2
  },
  "style": {
    "background": "#1e1e1e",
    "text": "#c0caf5",
    "accent_options": "#7aa2f7",
    "font_family": "JetBrainsMono Nerd Font",
    "item_font_size": 14
  },
  "position": {
    "anchor": "center"
  },
  "animation": {
    "type": "fade",
    "duration_ms": 200,
    "easing": "ease_out"
  }
}
```

---

## Core Models

### TooltipCommand

The root command object.

| Property | Type | Required | Default | Description |
|----------|------|----------|---------|-------------|
| `show` | `bool` | ✅ Yes | - | Show or hide the tooltip |
| `id` | `string` | No | `"main"` | Unique window identifier |
| `title` | `string` | No | `null` | Title text (displayed uppercase) |
| `timeout_ms` | `int` | No | `7000` | Auto-hide timeout (0 = persistent) |
| `items` | `TooltipItem[]` | No | `null` | List of key-description pairs |
| `content` | `string\|object` | No | `null` | Raw text or complex object |
| `navigation` | `string[]` | No | `null` | Navigation hints at bottom |
| `layout` | `LayoutConfig` | No | `null` | Layout configuration |
| `style` | `StyleConfig` | No | `null` | Style configuration |
| `position` | `PositionConfig` | No | `null` | Position configuration |
| `window` | `WindowConfig` | No | `null` | Window configuration |
| `animation` | `AnimationConfig` | No | `null` | Animation configuration |

### TooltipItem

Individual item in a list.

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `key` | `string` | ✅ Yes | Key or icon (supports NerdFont glyphs) |
| `description` | `string` | ✅ Yes | Description text |
| `color` | `string` | No | Optional hex color for this item |

**NerdFont Example:**
```json
{
  "key": "\uf15b",  // File icon (Chr(0xF15B) in AHK)
  "description": "Open file"
}
```

---

## Configuration Objects

### LayoutConfig

Controls item arrangement.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `mode` | `"grid"` \| `"list"` | `"list"` | Layout mode |
| `columns` | `int` | `1` | Number of columns (grid mode) |

### StyleConfig

Controls visual appearance.

**Colors** (hex format: `#RRGGBB` or `#AARRGGBB`):
- `background`: Background color
- `text`: Text color
- `border`: Border color
- `accent_options`: Color for item keys
- `accent_navigation`: Background for navigation items
- `navigation_text`: Text color for navigation

**Typography**:
- `title_font_size`: Title font size (default: 14)
- `item_font_size`: Item font size (default: 12)
- `navigation_font_size`: Navigation font size (default: 11)
- `font_family`: Font family name (supports NerdFonts!)

**Spacing**:
- `border_thickness`: Border thickness (default: 1)
- `corner_radius`: Corner radius (default: 8)
- `padding`: `[left, top, right, bottom]` (default: `[16, 16, 16, 16]`)

**Constraints**:
- `max_width`: Maximum width in pixels
- `max_height`: Maximum height in pixels

### PositionConfig

Controls window positioning.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `anchor` | `Anchor` | `"bottom_right"` | Anchor position on screen |
| `offset_x` | `int` | `0` | Horizontal offset from anchor |
| `offset_y` | `int` | `0` | Vertical offset from anchor |
| `x` | `int` | `null` | Absolute X position (overrides anchor) |
| `y` | `int` | `null` | Absolute Y position (overrides anchor) |
| `monitor` | `int` | `null` | Monitor index (0-based) |

**Anchor Values:**
- `"top_left"`, `"top_center"`, `"top_right"`
- `"center_left"`, `"center"`, `"center_right"`
- `"bottom_left"`, `"bottom_center"`, `"bottom_right"`

### WindowConfig

Controls window-level properties.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `topmost` | `bool` | `true` | Window stays on top |
| `click_through` | `bool` | `true` | Allow clicks to pass through |
| `opacity` | `double` | `0.98` | Window opacity (0.0-1.0) |

### AnimationConfig

Controls show/hide animations.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `type` | `AnimationType` | `"fade"` | Animation type |
| `duration_ms` | `int` | `200` | Animation duration |
| `easing` | `EasingFunction` | `"ease_out"` | Easing function |

**Animation Types:**
- `"none"`: No animation
- `"fade"`: Fade in/out
- `"slide_left"`: Slide from right to left
- `"slide_right"`: Slide from left to right
- `"slide_up"`: Slide from bottom to top
- `"slide_down"`: Slide from top to bottom

**Easing Functions:**
- `"linear"`: Constant speed
- `"ease_in"`: Slow start, fast end
- `"ease_out"`: Fast start, slow end
- `"ease_in_out"`: Slow start and end
- `"bounce"`: Bouncing effect

---

## Advanced Features

### NerdFont Icons

TooltipApp fully supports NerdFont glyphs. Simply specify the font family and use Unicode characters.

**AutoHotkey Example:**
```ahk
Icons := {
    file: Chr(0xF15B),      ; 
    folder: Chr(0xF07B),    ; 
    git: Chr(0xF1D3),       ; 
    search: Chr(0xF002)     ; 
}

items := []
items.Push({"key": Icons.file, "description": "Open file"})
items.Push({"key": Icons.git, "description": "Git status"})

json := Format('
(
{
    "show": true,
    "items": [{1}],
    "style": {
        "font_family": "JetBrainsMono Nerd Font"
    }
}
)', SerializeItems(items))
```

**Requirements:**
- Install a NerdFont (FiraCode, JetBrainsMono, Hack, etc.)
- Download from: https://www.nerdfonts.com/
- Specify `font_family` in `style` config

### Multi-Window Support

Display multiple independent tooltips using unique IDs.

```ahk
; Main menu
SendCommand('{"show": true, "id": "menu", "title": "MENU", ...}')

; Status indicator
SendCommand('{"show": true, "id": "status", "content": "INSERT", ...}')

; Hide only the menu
SendCommand('{"show": false, "id": "menu"}')
```

### Multi-Monitor Support

Position tooltips on specific monitors with DPI awareness.

```ahk
; Monitor 0 (primary), top-left
SendCommand('{
    "show": true,
    "id": "cpu",
    "content": "CPU: 45%",
    "position": {"monitor": 0, "anchor": "top_left"}
}')

; Monitor 1 (secondary), top-right
SendCommand('{
    "show": true,
    "id": "ram",
    "content": "RAM: 8.2GB",
    "position": {"monitor": 1, "anchor": "top_right"}
}')
```

### Custom Animations

Combine animation types with easing functions.

```ahk
; Smooth fade
"animation": {"type": "fade", "duration_ms": 300, "easing": "ease_out"}

; Bouncy slide
"animation": {"type": "slide_up", "duration_ms": 400, "easing": "bounce"}

; Fast slide
"animation": {"type": "slide_left", "duration_ms": 150, "easing": "ease_in"}
```

---

## AutoHotkey Integration

### Helper Function

```ahk
SendToTooltip(json) {
    pipe := "\\.\pipe\TooltipPipe"
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        file.Write(json)
        file.Close()
    } catch as err {
        MsgBox "Error: " . err.Message
    }
}
```

### Building JSON

```ahk
; Manual JSON construction
json := Format('
(
{
    "show": true,
    "title": "{1}",
    "items": {2},
    "style": {
        "background": "{3}",
        "font_family": "{4}"
    }
}
)', title, itemsJson, bgColor, fontFamily)

SendToTooltip(json)
```

---

## Examples

### Example 1: Simple Notification

```ahk
json := '
(
{
    "show": true,
    "title": "Task Complete",
    "content": "Pomodoro finished!",
    "timeout_ms": 3000,
    "animation": {"type": "fade"}
}
)'
SendToTooltip(json)
```

### Example 2: Which-Key Style Menu

```ahk
json := '
(
{
    "show": true,
    "title": "Leader Keys",
    "items": [
        {"key": "f", "description": "Find file"},
        {"key": "g", "description": "Git status"},
        {"key": "s", "description": "Search"}
    ],
    "navigation": ["ESC: Close"],
    "position": {"anchor": "center"},
    "timeout_ms": 0
}
)'
SendToTooltip(json)
```

### Example 3: NerdFont Icons Grid

```ahk
Icons := {
    file: Chr(0xF15B),
    folder: Chr(0xF07B),
    git: Chr(0xF1D3),
    terminal: Chr(0xF120)
}

json := Format('
(
{
    "show": true,
    "title": "Quick Actions",
    "items": [
        {"key": "{1}", "description": "Files"},
        {"key": "{2}", "description": "Explorer"},
        {"key": "{3}", "description": "Git"},
        {"key": "{4}", "description": "Terminal"}
    ],
    "layout": {"mode": "grid", "columns": 2},
    "style": {
        "font_family": "JetBrainsMono Nerd Font",
        "background": "#1e1e1e",
        "text": "#c0caf5"
    },
    "animation": {"type": "slide_up", "easing": "ease_out"}
}
)', Icons.file, Icons.folder, Icons.git, Icons.terminal)

SendToTooltip(json)
```

### Example 4: Custom Styled Error

```ahk
json := '
(
{
    "show": true,
    "title": "Error",
    "content": "Operation failed!",
    "style": {
        "background": "#2d1f1f",
        "text": "#ff6b6b",
        "border": "#ff0000",
        "border_thickness": 2,
        "corner_radius": 10
    },
    "position": {"anchor": "top_center"},
    "animation": {"type": "slide_down", "duration_ms": 300},
    "timeout_ms": 5000
}
)'
SendToTooltip(json)
```

### Example 5: Multi-Monitor Dashboard

```ahk
; CPU on primary monitor
SendToTooltip('
(
{
    "show": true,
    "id": "cpu",
    "content": "CPU: 45%",
    "position": {"monitor": 0, "anchor": "top_left", "offset_x": 20, "offset_y": 20},
    "timeout_ms": 0
}
)')

; RAM on secondary monitor
SendToTooltip('
(
{
    "show": true,
    "id": "ram",
    "content": "RAM: 8.2GB",
    "position": {"monitor": 1, "anchor": "top_right", "offset_x": -20, "offset_y": 20},
    "timeout_ms": 0
}
)')
```

---

## Performance

- **Cold start:** <500ms
- **Command processing:** <50ms (p95)
- **Memory usage:** <50MB steady state
- **Animation frame rate:** 60 FPS

---

## Logging

All operations are logged to `debug.log`:

```
[2025-11-29 21:00:00.123] [Information] TooltipApp started
[2025-11-29 21:00:00.456] [Debug] Listener 0 received command
[2025-11-29 21:00:00.478] [Information] Command processed: ID=main, Show=True
[2025-11-29 21:00:00.501] [Debug] AnimateShow called: Type=Fade, TargetOpacity=0.98
```

---

## Troubleshooting

### Icons show as boxes (�)

**Cause:** NerdFont not installed or wrong font name.

**Solution:**
1. Install a NerdFont from https://www.nerdfonts.com/
2. Verify font name in Windows: `Settings > Fonts`
3. Use exact font name in `font_family` (e.g., `"JetBrainsMono Nerd Font"`)

### Window not appearing

**Check:**
1. Is `TooltipApp.exe` running? (Check Task Manager)
2. Is `"show": true` in your JSON?
3. Check `debug.log` for errors

### Positioning issues

**Check:**
1. DPI scaling in Windows display settings
2. Monitor configuration (multi-monitor setups)
3. Use `offset_x` and `offset_y` for fine-tuning

---

## Support

For issues, feature requests, or questions, check `debug.log` first, then refer to the test scripts in `test/` directory for working examples.
