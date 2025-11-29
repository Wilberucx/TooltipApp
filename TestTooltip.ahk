#Requires AutoHotkey v2.0
#SingleInstance Force
#Include TooltipAPI.ahk

; Ensure the TooltipApp is running
if !ProcessExist("TooltipApp.exe") {
    if FileExist("TooltipApp.exe")
        Run "TooltipApp.exe"
    else
        MsgBox "TooltipApp.exe not found! Please build it first."
}

MsgBox "Press F1 to show the tooltip menu.`nPress ESC to hide it."

F1::
{
    items := []
    items.Push(Map("key", "w", "description", "Windows Management", "color", "#4ec9b0"))
    items.Push(Map("key", "p", "description", "Program Launcher", "color", "#ce9178"))
    items.Push(Map("key", "f", "description", "File Explorer", "color", "#dcdcaa"))
    items.Push(Map("key", "s", "description", "System Settings"))

    navigation := ["ESC: Close", "ENTER: Select"]

    Tooltip_Show("MAIN MENU", items, navigation)
}

Escape::
{
    Tooltip_Hide()
}
