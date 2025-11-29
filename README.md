# 🔷 Modern Tooltip Tool

A high-performance, modern tooltip system for AutoHotkey, inspired by Neovim's `which-key`.
Built with C# (WPF) and communicates via Named Pipes for instant responsiveness.

## 🚀 Features

- **Modern UI**: Glassmorphism, animations, and rounded corners.
- **Dynamic Layout**: Automatically adjusts size based on content.
- **Fast IPC**: Uses Named Pipes instead of file watching for <1ms latency.
- **Simple API**: Easy integration with AutoHotkey.

## 🧠 How It Works

This tool operates on a **Client-Server** model designed for speed and efficiency:

1.  **The Server (C# App)**:
    - `TooltipApp.exe` runs in the background as a **Named Pipe Server**.
    - It listens on `\\.\pipe\TooltipPipe`.
    - It waits asynchronously for incoming JSON strings.
    - When data arrives, it deserializes the JSON and updates the WPF UI on the main thread.

2.  **The Client (AutoHotkey)**:
    - Your AHK script acts as the client.
    - Using `TooltipAPI.ahk`, it connects to the pipe, writes a JSON command, and disconnects.
    - This process is extremely fast, allowing for "instant" UI updates without disk I/O lag.

## 📦 Installation

1. **Build**:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```
2. **Run**:
   Start `TooltipApp.exe`. It will run in the background (hidden) waiting for commands.

## 🔗 AutoHotkey Integration

### 1. Include the Library
Copy `TooltipAPI.ahk` to your script directory and include it:

```autohotkey
#Include TooltipAPI.ahk
```

### 2. Show a Menu
Create an array of maps for your items and call `Tooltip_Show`:

```autohotkey
; Define your items
items := []
items.Push(Map("key", "w", "description", "Windows"))
items.Push(Map("key", "p", "description", "Programs"))
items.Push(Map("key", "x", "description", "Exit"))

; Show the tooltip
; Args: Title, Items, Navigation (optional), Timeout (default 7000ms)
Tooltip_Show("COMMAND PALETTE", items)
```

### 3. Hide the Menu
```autohotkey
Tooltip_Hide()
```
# 🔷 Modern Tooltip Tool

A high-performance, modern tooltip system for AutoHotkey, inspired by Neovim's `which-key`.
Built with C# (WPF) and communicates via Named Pipes for instant responsiveness.

## 🚀 Features

- **Modern UI**: Glassmorphism, animations, and rounded corners.
- **Dynamic Layout**: Automatically adjusts size based on content.
- **Fast IPC**: Uses Named Pipes instead of file watching for <1ms latency.
- **Simple API**: Easy integration with AutoHotkey.

## 🧠 How It Works

This tool operates on a **Client-Server** model designed for speed and efficiency:

1.  **The Server (C# App)**:
    - `TooltipApp.exe` runs in the background as a **Named Pipe Server**.
    - It listens on `\\.\pipe\TooltipPipe`.
    - It waits asynchronously for incoming JSON strings.
    - When data arrives, it deserializes the JSON and updates the WPF UI on the main thread.

2.  **The Client (AutoHotkey)**:
    - Your AHK script acts as the client.
    - Using `TooltipAPI.ahk`, it connects to the pipe, writes a JSON command, and disconnects.
    - This process is extremely fast, allowing for "instant" UI updates without disk I/O lag.

## 📦 Installation

1. **Build**:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```
2. **Run**:
   Start `TooltipApp.exe`. It will run in the background (hidden) waiting for commands.

## 🔗 AutoHotkey Integration

### 1. Include the Library
Copy `TooltipAPI.ahk` to your script directory and include it:

```autohotkey
#Include TooltipAPI.ahk
```

### 2. Show a Menu
Create an array of maps for your items and call `Tooltip_Show`:

```autohotkey
; Define your items
items := []
items.Push(Map("key", "w", "description", "Windows"))
items.Push(Map("key", "p", "description", "Programs"))
items.Push(Map("key", "x", "description", "Exit"))

; Show the tooltip
; Args: Title, Items, Navigation (optional), Timeout (default 7000ms)
Tooltip_Show("COMMAND PALETTE", items)
```

### 3. Hide the Menu
```autohotkey
Tooltip_Hide()
      "color": "#ff0000"     // Optional override color for this specific key
    }
  ],
  "navigation": [            // Optional bottom bar
    "ESC: Close",
    "ENTER: Select"
  ],
  "style": {                 // Optional styling overrides
    // Colors (Hex)
    "background": "#1e1e1e",
    "text": "#ffffff",
    "border": "#404040",
    "accent_options": "#dbd6b9",      // Color for item keys
    "accent_navigation": "#2d2d2d",   // Background for nav items
    "navigation_text": "#888888",
    
    // Dimensions
    "border_thickness": 1,
    "corner_radius": 8,
    "padding": [16, 16, 16, 16],      // [left, top, right, bottom]
    "max_width": 800,
    "max_height": 600,

    // Typography
    "title_font_size": 14,
    "item_font_size": 12,
    "navigation_font_size": 11
  },
  "position": {              // Optional positioning
    // Anchors: 
    // top_left, top_center, top_right
    // center_left, center, center_right
    // bottom_left, bottom_center, bottom_right
    // manual
    "anchor": "bottom_center", 
    
# 🔷 Modern Tooltip Tool

A high-performance, modern tooltip system for AutoHotkey, inspired by Neovim's `which-key`.
Built with C# (WPF) and communicates via Named Pipes for instant responsiveness.

## 🚀 Features

- **Modern UI**: Glassmorphism, animations, and rounded corners.
- **Dynamic Layout**: Automatically adjusts size based on content.
- **Fast IPC**: Uses Named Pipes instead of file watching for <1ms latency.
- **Simple API**: Easy integration with AutoHotkey.

## 🧠 How It Works

This tool operates on a **Client-Server** model designed for speed and efficiency:

1.  **The Server (C# App)**:
    - `TooltipApp.exe` runs in the background as a **Named Pipe Server**.
    - It listens on `\\.\pipe\TooltipPipe`.
    - It waits asynchronously for incoming JSON strings.
    - When data arrives, it deserializes the JSON and updates the WPF UI on the main thread.

2.  **The Client (AutoHotkey)**:
    - Your AHK script acts as the client.
    - Using `TooltipAPI.ahk`, it connects to the pipe, writes a JSON command, and disconnects.
    - This process is extremely fast, allowing for "instant" UI updates without disk I/O lag.

## 📦 Installation

1. **Build**:
   ```bash
   dotnet publish -c Release -r win-x64 --self-contained
   ```
2. **Run**:
   Start `TooltipApp.exe`. It will run in the background (hidden) waiting for commands.

## 🔗 AutoHotkey Integration

### 1. Include the Library
Copy `TooltipAPI.ahk` to your script directory and include it:

```autohotkey
#Include TooltipAPI.ahk
```

### 2. Show a Menu
Create an array of maps for your items and call `Tooltip_Show`:

```autohotkey
; Define your items
items := []
items.Push(Map("key", "w", "description", "Windows"))
items.Push(Map("key", "p", "description", "Programs"))
items.Push(Map("key", "x", "description", "Exit"))

; Show the tooltip
; Args: Title, Items, Navigation (optional), Timeout (default 7000ms)
Tooltip_Show("COMMAND PALETTE", items)
```

### 3. Hide the Menu
```autohotkey
Tooltip_Hide()
      "color": "#ff0000"     // Optional override color for this specific key
    }
  ],
  "navigation": [            // Optional bottom bar
    "ESC: Close",
    "ENTER: Select"
  ],
  "style": {                 // Optional styling overrides
    // Colors (Hex)
    "background": "#1e1e1e",
    "text": "#ffffff",
    "border": "#404040",
    "accent_options": "#dbd6b9",      // Color for item keys
    "accent_navigation": "#2d2d2d",   // Background for nav items
    "navigation_text": "#888888",
    
    // Dimensions
    "border_thickness": 1,
    "corner_radius": 8,
    "padding": [16, 16, 16, 16],      // [left, top, right, bottom]
    "max_width": 800,
    "max_height": 600,

    // Typography
    "title_font_size": 14,
    "item_font_size": 12,
    "navigation_font_size": 11
  },
  "position": {              // Optional positioning
    // Anchors: 
    // top_left, top_center, top_right
    // center_left, center, center_right
    // bottom_left, bottom_center, bottom_right
    // manual
    "anchor": "bottom_center", 
    
    // Offsets (applied to anchor)
    "offset_x": 0,
    "offset_y": 50,

    // Absolute coordinates (only used if anchor = "manual")
    "x": 100,
    "y": 100
  }
}
```

## 🖥️ Multi-Window Support

You can display multiple independent tooltips simultaneously by using the `id` property.

**Example: Main Menu + Status Pill**

1.  **Main Menu**: Send `{"id": "main", "title": "MENU", ...}`
2.  **Status Pill**: Send `{"id": "status", "title": "INSERT MODE", "position": {"anchor": "bottom_right"}, ...}`

They will operate independently. Hiding "main" will not hide "status".