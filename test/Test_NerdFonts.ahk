; ================================================================
; Test: NerdFont Icons Support
; Demonstrates which-key style keybindings with NerdFont icons
; ================================================================

#Requires AutoHotkey v2.0

; IMPORTANT: You must have a NerdFont installed
; Recommended: FiraCode Nerd Font, JetBrainsMono Nerd Font, or Hack Nerd Font
; Download from: https://www.nerdfonts.com/

; Path to TooltipApp
TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"

; Start TooltipApp if not running
if !ProcessExist("TooltipApp.exe") {
    Run TooltipAppPath
    Sleep 1000
}

; NerdFont Icons (Unicode codes)
Icons := {
    file: Chr(0xF15B),        ; 
    folder: Chr(0xF07B),      ; 
    git: Chr(0xF1D3),         ; 
    search: Chr(0xF002),      ; 
    terminal: Chr(0xF120),    ; 
    save: Chr(0xF0C7),        ; 
    settings: Chr(0xF013),    ; 
    buffer: Chr(0xF15C),      ; 
    window: Chr(0xF2D0),      ; 
    help: Chr(0xF059),        ; 
    quit: Chr(0xF00D),        ; 
    code: Chr(0xE796),        ; 
    debug: Chr(0xF188),       ; 
    package: Chr(0xF487)      ; 
}

; Colors
Colors := {
    bg: "#1e1e1e",
    text: "#c0caf5",
    border: "#414868",
    accent: "#7aa2f7",
    green: "#9ece6a",
    orange: "#e0af68",
    red: "#f7768e"
}

; ================================================================
; F1: Which-Key Style (List Layout)
; ================================================================
F1:: {
    global Icons, Colors
    
    items := []
    
    ; File operations
    items.Push(CreateItem(Icons.file . " f", "Find file", Colors.green))
    items.Push(CreateItem(Icons.save . " w", "Write buffer", Colors.green))
    items.Push(CreateItem(Icons.folder . " e", "Explorer", Colors.green))
    
    ; Git operations
    items.Push(CreateItem(Icons.git . " g", "Git status", Colors.accent))
    items.Push(CreateItem(Icons.git . " c", "Git commit", Colors.accent))
    items.Push(CreateItem(Icons.git . " p", "Git push", Colors.accent))
    
    ; Search
    items.Push(CreateItem(Icons.search . " s", "Search project", Colors.orange))
    items.Push(CreateItem(Icons.search . " r", "Replace", Colors.orange))
    
    ; Terminal
    items.Push(CreateItem(Icons.terminal . " t", "Toggle terminal", Colors.red))
    
    ; Window management
    items.Push(CreateItem(Icons.window . " h", "Split horizontal", Colors.text))
    items.Push(CreateItem(Icons.window . " v", "Split vertical", Colors.text))
    
    ; Other
    items.Push(CreateItem(Icons.settings . " ,", "Settings", Colors.text))
    items.Push(CreateItem(Icons.help . " ?", "Help", Colors.text))
    items.Push(CreateItem(Icons.quit . " q", "Quit", Colors.red))
    
    itemsJson := "[" . ArrayJoin(items, ",") . "]"
    
    jsonTemplate := '
    (
    {
        "show": true,
        "id": "whichkey_list",
        "title": "{1} Leader Keys",
        "items": {2},
        "navigation": ["ESC: Close", "F2: Switch to Grid"],
        "layout": {
            "mode": "list"
        },
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "{3}",
            "text": "{4}",
            "border": "{5}",
            "accent_options": "{6}",
            "accent_navigation": "{5}",
            "title_font_size": 16,
            "item_font_size": 14,
            "corner_radius": 8,
            "padding": [20, 15, 20, 15],
            "max_width": 600,
            "font_family": "JetBrainsMono Nerd Font"
        },
        "animation": {
            "type": "fade",
            "duration_ms": 150
        },
        "timeout_ms": 0
    }
    )'
    
    json := Format(jsonTemplate, Icons.code, itemsJson, Colors.bg, Colors.text, Colors.border, Colors.accent)
    SendToTooltip(json)
}

; ================================================================
; F2: Grid Layout (4 columns)
; ================================================================
F2:: {
    global Icons, Colors
    
    items := []
    
    ; Create a grid of common operations
    items.Push(CreateItem(Icons.file, "Files", Colors.green))
    items.Push(CreateItem(Icons.folder, "Explorer", Colors.green))
    items.Push(CreateItem(Icons.search, "Search", Colors.orange))
    items.Push(CreateItem(Icons.save, "Save", Colors.green))
    
    items.Push(CreateItem(Icons.git, "Git", Colors.accent))
    items.Push(CreateItem(Icons.terminal, "Terminal", Colors.red))
    items.Push(CreateItem(Icons.buffer, "Buffers", Colors.text))
    items.Push(CreateItem(Icons.window, "Windows", Colors.text))
    
    items.Push(CreateItem(Icons.code, "Code", Colors.accent))
    items.Push(CreateItem(Icons.debug, "Debug", Colors.orange))
    items.Push(CreateItem(Icons.package, "Packages", Colors.text))
    items.Push(CreateItem(Icons.settings, "Settings", Colors.text))
    
    itemsJson := "[" . ArrayJoin(items, ",") . "]"
    
    jsonTemplate := '
    (
    {
        "show": true,
        "id": "whichkey_grid",
        "title": "{1} Quick Actions",
        "items": {2},
        "navigation": ["ESC: Close", "F1: Switch to List"],
        "layout": {
            "mode": "grid",
            "columns": 4
        },
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "{3}",
            "text": "{4}",
            "border": "{5}",
            "accent_options": "{6}",
            "accent_navigation": "{5}",
            "title_font_size": 16,
            "item_font_size": 14,
            "corner_radius": 8,
            "padding": [20, 15, 20, 15],
            "max_width": 700,
            "font_family": "FiraCode Nerd Font"
        },
        "animation": {
            "type": "fade",
            "duration_ms": 150
        },
        "timeout_ms": 0
    }
    )'
    
    json := Format(jsonTemplate, Icons.code, itemsJson, Colors.bg, Colors.text, Colors.border, Colors.accent)
    SendToTooltip(json)
}

; ================================================================
; ESC: Close
; ================================================================
Esc:: {
    json := '{"show": false, "id": "whichkey_list"}'
    SendToTooltip(json)
    json := '{"show": false, "id": "whichkey_grid"}'
    SendToTooltip(json)
}

; ================================================================
; Helpers
; ================================================================
CreateItem(key, desc, color) {
    ; Escape quotes in strings
    keyEscaped := StrReplace(key, '"', '\"')
    descEscaped := StrReplace(desc, '"', '\"')
    colorEscaped := StrReplace(color, '"', '\"')
    
    return Format('{"key": "{1}", "description": "{2}", "color": "{3}"}', keyEscaped, descEscaped, colorEscaped)
}

ArrayJoin(arr, separator) {
    result := ""
    for index, value in arr {
        result .= value
        if (index < arr.Length)
            result .= separator
    }
    return result
}

SendToTooltip(json) {
    pipe := "\\.\pipe\TooltipPipe"
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        file.Write(json)
        file.Close()
    } catch {
        ; Ignore if pipe is busy
    }
}

; ================================================================
; Help
; ================================================================
F12:: {
    global Icons
    help := Format("
    (
    {1} NERDFONTS TEST
    
    F1  - Which-Key Style (List)
    F2  - Grid Layout (4 columns)
    ESC - Close tooltips
    
    REQUIREMENTS:
    You need a NerdFont installed on your system.
    
    Recommended fonts:
    - FiraCode Nerd Font
    - JetBrainsMono Nerd Font
    - Hack Nerd Font
    
    Download: https://www.nerdfonts.com/
    
    If you don't see icons, install a NerdFont
    and update font_family in the script.
    )", Icons.help)
    
    MsgBox help, "NerdFonts Test - Help"
}
