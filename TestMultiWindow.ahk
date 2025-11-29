#Requires AutoHotkey v2.0
#SingleInstance Force
#Include TooltipAPI.ahk

; Ensure the TooltipApp is running
exePath := "bin\Release\net8.0-windows\win-x64\publish\TooltipApp.exe"

if !ProcessExist("TooltipApp.exe") {
    if FileExist(exePath)
        Run exePath
    else if FileExist("TooltipApp.exe")
        Run "TooltipApp.exe"
    else
        MsgBox "TooltipApp.exe not found in build folder or root! Please build it first."
}

MsgBox "Press F3 to test MULTI-WINDOW support.`n1. Shows Main Menu (Center)`n2. Shows Status Pill (Bottom Right)`n3. Hides Main Menu (Status stays)"

F3::
{
    ; --- 1. Show Main Menu (ID: main) ---
    items := []
    items.Push(Map("key", "1", "description", "Option One"))
    items.Push(Map("key", "2", "description", "Option Two"))
    
    menuObj := Map()
    menuObj["id"] := "main"
    menuObj["show"] := true
    menuObj["title"] := "MAIN MENU"
    menuObj["items"] := items
    menuObj["position"] := Map("anchor", "center")
    
    jsonStr := Tooltip_Serialize(menuObj)
    MsgBox "Sending JSON: " . jsonStr ; Uncomment to debug JSON
    Tooltip_SendRaw(jsonStr)

    Sleep 500

    ; --- 2. Show Status Pill (ID: status) ---
    statusStyle := Map()
    statusStyle["background"] := "#007acc"
    statusStyle["border"] := "#007acc"
    statusStyle["corner_radius"] := 20
    statusStyle["title_font_size"] := 12
    statusStyle["padding"] := [10, 5, 10, 5]

    statusPos := Map()
    statusPos["anchor"] := "bottom_right"
    statusPos["offset_x"] := -20
    statusPos["offset_y"] := 20

    statusObj := Map()
    statusObj["id"] := "status"
    statusObj["show"] := true
    statusObj["title"] := "MODE: INSERT"
    statusObj["style"] := statusStyle
    statusObj["position"] := statusPos
    statusObj["timeout_ms"] := 0 ; Persistent

    Tooltip_SendRaw(Tooltip_Serialize(statusObj))

    Sleep 2000

    ; --- 3. Hide Main Menu (ID: main) ---
    hideMenu := Map()
    hideMenu["id"] := "main"
    hideMenu["show"] := false
    
    Tooltip_SendRaw(Tooltip_Serialize(hideMenu))
    
    MsgBox "Main Menu hidden. Status Pill should still be visible.`nPress OK to hide Status Pill."

    ; --- 4. Hide Status Pill (ID: status) ---
    hideStatus := Map()
    hideStatus["id"] := "status"
    hideStatus["show"] := false
    
    Tooltip_SendRaw(Tooltip_Serialize(hideStatus))
}

Escape::
{
    Tooltip_Hide() ; Hides "main" by default if we didn't update API, but let's check API
    ; Our API Tooltip_Hide() sends {"show": false}, which defaults to id="main" in C#
    
    ; Also hide status explicitly
    hideStatus := Map()
    hideStatus["id"] := "status"
    hideStatus["show"] := false
    Tooltip_SendRaw(Tooltip_Serialize(hideStatus))
}
