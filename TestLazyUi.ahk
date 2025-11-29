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

MsgBox "Press F2 to show the Lazy UI Dashboard.`nPress ESC to hide it."

F2::
{
    content := Map()
    content["title"] := "Hybrid Manager"
    content["status"] := "clean"
    
    stats := Map()
    stats["loaded"] := 12
    stats["total"] := 15
    stats["time"] := "45ms"
    content["stats"] := stats
    
    sections := []
    
    sec1 := Map()
    sec1["title"] := "Core Plugins"
    items1 := []
    items1.Push(Map("name", "hybrid_actions", "status", "loaded", "message", "v1.0.2", "details", "Core management functions"))
    items1.Push(Map("name", "vim_actions", "status", "error", "message", "Syntax Error: Line 45", "details", "Vim emulation layer"))
    sec1["items"] := items1
    sections.Push(sec1)

    sec2 := Map()
    sec2["title"] := "User Plugins"
    items2 := []
    items2.Push(Map("name", "custom_script", "status", "disabled", "message", "Off", "details", "User custom script"))
    items2.Push(Map("name", "window_manager", "status", "pending", "message", "Loading...", "details", "Window management"))
    sec2["items"] := items2
    sections.Push(sec2)
    
    content["sections"] := sections
    
    actions := []
    actions.Push(Map("key", "I", "label", "Install"))
    actions.Push(Map("key", "U", "label", "Update"))
    actions.Push(Map("key", "C", "label", "Clean"))
    actions.Push(Map("key", "X", "label", "Close"))
    content["actions"] := actions
    
    logs := []
    logs.Push(Map("time", "10:45:01", "level", "info", "message", "System started"))
    logs.Push(Map("time", "10:45:02", "level", "error", "message", "Failed to load 'vim_actions.ahk'"))
    logs.Push(Map("time", "10:45:05", "level", "success", "message", "Core plugins loaded"))
    logs.Push(Map("time", "10:45:06", "level", "warning", "message", "High memory usage detected"))
    content["logs"] := logs

    payload := Map()
    payload["tooltip_type"] := "lazy_ui"
    payload["show"] := true
    payload["content"] := content
    
    ; Optional: Set style or position if needed, but defaults should work
    style := Map()
    style["max_width"] := 800
    style["max_height"] := 600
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
