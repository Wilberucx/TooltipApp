#Requires AutoHotkey v2.0
#SingleInstance Force
#Include TooltipAPI.ahk

if !ProcessExist("TooltipApp.exe") {
    if FileExist("bin\Debug\net8.0-windows\TooltipApp.exe")
        Run "bin\Debug\net8.0-windows\TooltipApp.exe"
    else if FileExist("TooltipApp.exe")
        Run "TooltipApp.exe"
    else
        MsgBox "TooltipApp.exe not found! Please build it first."
}

MsgBox "Press F3 to show the CUSTOMIZED Lazy UI (Relaxed, Blue Theme).`nPress ESC to hide it."

F3::
{
    content := Map()
    content["title"] := "Custom Manager"
    content["status"] := "clean"
    
    stats := Map()
    stats["loaded"] := 12
    stats["total"] := 15
    stats["time"] := "45ms"
    content["stats"] := stats
    
    ; Custom Settings
    settings := Map()
    settings["density"] := "relaxed"
    settings["font_size"] := 16
    content["settings"] := settings

    ; Custom Theme
    theme := Map()
    theme["clean"] := "#7aa2f7" ; Blue instead of Green
    theme["error"] := "#bb9af7" ; Purple instead of Red
    content["theme"] := theme
    
    sections := []
    
    sec1 := Map()
    sec1["title"] := "Core Plugins"
    items1 := []
    items1.Push(Map("name", "hybrid_actions", "status", "loaded", "message", "v1.0.2"))
    items1.Push(Map("name", "vim_actions", "status", "error", "message", "Syntax Error"))
    sec1["items"] := items1
    sections.Push(sec1)

    sec2 := Map()
    sec2["title"] := "User Plugins"
    items2 := []
    items2.Push(Map("name", "custom_script", "status", "disabled", "message", "Off"))
    items2.Push(Map("name", "window_manager", "status", "pending", "message", "Loading..."))
    sec2["items"] := items2
    sections.Push(sec2)
    
    content["sections"] := sections
    
    actions := []
    actions.Push(Map("key", "I", "label", "Install"))
    actions.Push(Map("key", "U", "label", "Update"))
    content["actions"] := actions
    
    logs := []
    logs.Push(Map("time", "10:45:01", "level", "info", "message", "System started"))
    logs.Push(Map("time", "10:45:02", "level", "error", "message", "Failed to load 'vim_actions.ahk'"))
    content["logs"] := logs

    payload := Map()
    payload["tooltip_type"] := "lazy_ui"
    payload["show"] := true
    payload["content"] := content
    
    ; Larger window for relaxed mode
    style := Map()
    style["max_width"] := 1000
    style["max_height"] := 800
    payload["style"] := style

    position := Map()
    position["anchor"] := "center"
    payload["position"] := position
    
    jsonStr := Tooltip_Serialize(payload)
    Tooltip_SendRaw(jsonStr)
}

Escape::
{
    Tooltip_Hide()
}
