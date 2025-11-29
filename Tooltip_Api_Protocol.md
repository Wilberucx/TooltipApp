# TooltipApp API Protocol Documentation

**Version:** 2.0  
**Target Framework:** .NET 9.0  
**Last Updated:** 2025-11-28

---

## Table of Contents

1. [Overview](#overview)
2. [Design Philosophy](#design-philosophy)
3. [Communication Protocol](#communication-protocol)
4. [Core Models](#core-models)
5. [Configuration Objects](#configuration-objects)
6. [AutoHotkey Integration](#autohotkey-integration)
7. [Examples](#examples)
8. [Migration Guide](#migration-guide)

---

## Overview

TooltipApp is a flexible, future-proof WPF application that provides dynamic, non-intrusive UI overlays for AutoHotkey scripts. It uses a named pipe for communication and supports ANY configuration without restrictions.

### Key Features

- **Zero Restrictions**: Accept ANY combination of properties
- **Future-Proof**: New C# features automatically available in AutoHotkey
- **Multi-Window**: Support multiple tooltips with unique IDs
- **Multi-Monitor**: Position tooltips on specific monitors
- **Animations**: Fade and slide animations with easing functions
- **Themes**: Hot-reload capable theme system
- **Backward Compatible**: Legacy `tooltip_type` presets still supported

---

## Design Philosophy

### The Platform Principle

TooltipApp is a **PLATFORM**, not a collection of specific functions. It must support ANY configuration without restrictions.

**Core Tenets:**

1. **Zero Restrictions**: `ShowTooltip()` must accept ANY combination of properties
2. **Future-Proof**: When C# adds new features, they're immediately available in AHK
3. **Theme as Defaults**: Theme provides sensible defaults, user can override ANY property
4. **Universal Compatibility**: Works for simple scripts and complex frameworks alike

---

## Communication Protocol

### Named Pipe

- **Pipe Name:** `\\.\pipe\TooltipPipe`
- **Direction:** One-way (AutoHotkey → C#)
- **Format:** JSON (UTF-8)
- **Mode:** Fire-and-forget (no response)

### JSON Structure

```json
{
  "show": true,
  "id": "main",
  "title": "Menu Title",
  "timeout_ms": 7000,
  "items": [
    {"key": "a", "description": "Action A"},
    {"key": "b", "description": "Action B", "color": "#ff0000"}
  ],
  "navigation": ["ESC: Exit", "BACKSPACE: Back"],
  "layout": {
    "mode": "grid",
    "columns": 4
  },
  "style": {
    "background": "#1e1e1e",
    "text": "#ffffff",
    "border": "#333333",
    "accent_options": "#dbd6b9",
    "title_font_size": 14,
    "item_font_size": 12,
    "padding": [16, 12, 16, 12]
  },
  "position": {
    "anchor": "bottom_right",
    "offset_x": -10,
    "offset_y": -50,
    "monitor": 0
  },
  "window": {
    "topmost": true,
    "click_through": true,
    "opacity": 0.98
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

The root command object sent via named pipe.

| Property | Type | Required | Default | Description |
|----------|------|----------|---------|-------------|
| `show` | `bool` | ✅ Yes | - | Show or hide the tooltip |
| `id` | `string` | No | `"main"` | Unique identifier for this tooltip window |
| `title` | `string` | No | `null` | Title text (displayed uppercase) |
| `timeout_ms` | `int` | No | `7000` | Auto-hide timeout (0 = persistent) |
| `items` | `TooltipItem[]` | No | `null` | List of key-description pairs |
| `content` | `object` | No | `null` | Raw text OR complex object (lazy_ui) |
| `navigation` | `string[]` | No | `null` | Navigation hints at bottom |
| `layout` | `LayoutConfig` | No | `null` | Layout configuration |
| `style` | `StyleConfig` | No | `null` | Style configuration |
| `position` | `PositionConfig` | No | `null` | Position configuration |
| `window` | `WindowConfig` | No | `null` | Window configuration |
| `animation` | `AnimationConfig` | No | `null` | Animation configuration |

**Legacy Fields (Deprecated):**
- `tooltip_type`: Use explicit properties instead
- `layout_mode`: Use `layout.mode` instead
- `columns`: Use `layout.columns` instead
- `topmost`: Use `window.topmost` instead
- `click_through`: Use `window.click_through` instead
- `opacity`: Use `window.opacity` instead

### TooltipItem

Individual item in a tooltip list.

| Property | Type | Required | Description |
|----------|------|----------|-------------|
| `key` | `string` | ✅ Yes | Key or shortcut text |
| `description` | `string` | ✅ Yes | Description or action text |
| `color` | `string` | No | Optional hex color for this item |

---

## Configuration Objects

### LayoutConfig

Controls how items are displayed.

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
- `accent_options`: Color for option keys
- `accent_navigation`: Background for navigation items
- `navigation_text`: Text color for navigation

**Typography**:
- `title_font_size`: Title font size (default: 14)
- `item_font_size`: Item font size (default: 12)
- `navigation_font_size`: Navigation font size (default: 11)
- `font_family`: Font family name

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
- `"slide_left"`, `"slide_right"`, `"slide_up"`, `"slide_down"`: Slide animations

**Easing Functions:**
- `"linear"`, `"ease_in"`, `"ease_out"`, `"ease_in_out"`, `"bounce"`

---

## AutoHotkey Integration

### Unified API

```ahk
/**
 * ShowTooltip - Universal tooltip display function
 * 
 * @param title - Title text (optional)
 * @param content - Content: "k:desc|..." string, array of items, or plain text
 * @param opts - Map/Object with ANY JSON protocol property
 */
ShowTooltip(title := "", content := "", opts := 0) {
    cmd := Map()
    cmd["show"] := true
    
    if (title != "")
        cmd["title"] := title
    
    ; Auto-detect content type
    if (IsObject(content)) {
        cmd["items"] := content
    } else if (content != "") {
        if (InStr(content, ":") && InStr(content, "|"))
            cmd["items"] := BuildItemObjects(content)
        else
            cmd["content"] := content
    }
    
    ; Merge user options
    if (IsObject(opts)) {
        for key, value in opts
            cmd[key] := value
    }
    
    json := SerializeJson(cmd)
    SendToTooltipApp(json)
}

/**
 * HideTooltip - Hide specific tooltip by ID
 */
HideTooltip(id := "main") {
    SendToTooltipApp(SerializeJson(Map("show", false, "id", id)))
}
```

---

## Examples

### Example 1: Simple Notification

```ahk
ShowTooltip("Task Complete", "Pomodoro finished!", {
    timeout_ms: 3000
})
```

### Example 2: Custom Position

```ahk
ShowTooltip("Alert", "Custom position", {
    position: {anchor: "top_right", offset_x: -20, offset_y: 100},
    timeout_ms: 3000
})
```

### Example 3: Multi-Monitor Dashboard

```ahk
; CPU on monitor 1, top-left
ShowTooltip("CPU", "45%", {
    id: "cpu",
    position: {monitor: 1, anchor: "top_left"},
    timeout_ms: 0
})

; RAM on monitor 2, top-right
ShowTooltip("RAM", "8.2GB", {
    id: "ram",
    position: {monitor: 2, anchor: "top_right"},
    timeout_ms: 0
})
```

### Example 4: Context Menu at Mouse

```ahk
MouseGetPos(&x, &y)
ShowTooltip("Actions", items, {
    position: {x: x, y: y},
    timeout_ms: 0
})
```

### Example 5: Grid Layout Menu

```ahk
ShowTooltip("Leader Menu", "a:Action A|b:Action B|c:Action C|d:Action D", {
    layout: {mode: "grid", columns: 2},
    position: {anchor: "bottom_center"},
    navigation: ["ESC: Exit"]
})
```

### Example 6: Styled Notification

```ahk
ShowTooltip("Error", "Operation failed!", {
    style: {
        background: "#2d1f1f",
        text: "#ff6b6b",
        border: "#ff0000",
        border_thickness: 2
    },
    timeout_ms: 5000
})
```

---

## Migration Guide

### From Old API to New API

**Old (Deprecated):**
```ahk
ShowCSharpTooltip("Menu", "a:Action A|b:Action B", ["ESC: Exit"], 5000)
ShowBottomRightListTooltip("Status", items, [], 0)
```

**New (Recommended):**
```ahk
ShowTooltip("Menu", "a:Action A|b:Action B", {
    navigation: ["ESC: Exit"],
    timeout_ms: 5000
})

ShowTooltip("Status", items, {
    layout: {mode: "list"},
    position: {anchor: "bottom_right"},
    timeout_ms: 0
})
```

### Legacy `tooltip_type` Migration

The old `tooltip_type` field is automatically migrated:

| Old `tooltip_type` | New Configuration |
|--------------------|-------------------|
| `"leader"` | `layout: {mode: "grid", columns: 4}`, `position: {anchor: "bottom_center"}` |
| `"status_persistent"` | `position: {anchor: "bottom_right"}`, `timeout_ms: 0` |
| `"sidebar_right"` | `position: {anchor: "center_right"}` |
| `"bottom_right_list"` | `layout: {mode: "list"}`, `position: {anchor: "bottom_right"}` |
| `"text_block"` | `layout: {mode: "list"}`, content as string |
| `"lazy_ui"` | `layout: {mode: "list"}`, content as LazyUiContent object |

---

## Future Extensibility

When new features are added to the C# application, they become immediately available in AutoHotkey by adding properties to the `opts` object:

```ahk
; Future feature example: blur effects
ShowTooltip("Modern", items, {
    window: {enable_acrylic_blur: true, blur_amount: 0.7}
})
```

No AutoHotkey code changes needed—just update the C# application and use the new properties!

---

## Performance Targets

- **Cold start:** <500ms
- **Command processing:** <50ms (p95)
- **Memory usage:** <50MB steady state
- **CPU usage:** <5% idle, <15% active

---

## Logging

All operations are logged to `debug.log` with structured logging:

```
[2025-11-28 23:54:21.123] [Information] TooltipApp started
[2025-11-28 23:54:21.456] [Debug] Received command: {"show":true,"id":"main",...}
[2025-11-28 23:54:21.478] [Information] Command processed: ID=main, Show=True
```

---

## Support

For issues, feature requests, or questions, please refer to the main project repository.
