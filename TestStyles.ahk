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

MsgBox "Press F2 to show the ADVANCED STYLED tooltip menu.`nPress ESC to hide it."

F2::
{
    items := []
    items.Push(Map("key", "w", "description", "Windows Management", "color", "#ff0000")) ; Red Key
    items.Push(Map("key", "p", "description", "Program Launcher", "color", "#00ff00")) ; Green Key
    items.Push(Map("key", "f", "description", "File Explorer", "color", "#0000ff")) ; Blue Key

    navigation := ["ESC: Close", "ENTER: Select"]

    ; Advanced Style Object
    style := Map()
    style["background"] := "#200020" ; Dark Purple Background
    style["border"] := "#ff00ff"     ; Magenta Border
    style["border_thickness"] := 2
    style["corner_radius"] := 15
    style["title_font_size"] := 20
    style["item_font_size"] := 16
    style["accent_navigation"] := "#400040"
    style["navigation_text"] := "#ff00ff"
    
    ; Advanced Position Object
    pos := Map()
    pos["anchor"] := "top_right"
    pos["offset_x"] := -50
    pos["offset_y"] := 50

    jsonObj := Map()
    jsonObj["show"] := true
    jsonObj["title"] := "ADVANCED STYLES"
    jsonObj["items"] := items
    jsonObj["navigation"] := navigation
    jsonObj["style"] := style
    jsonObj["position"] := pos
    jsonObj["timeout_ms"] := 5000

    ; Manually serialize because our simple serializer in TooltipAPI might need updates for nested maps if not robust enough.
    ; But let's try the library function first, assuming it handles nested maps recursively (it does).
    
    Tooltip_Show_Advanced(jsonObj)
}

Tooltip_Show_Advanced(jsonObj) {
    jsonStr := Tooltip_Serialize(jsonObj)
    Tooltip_SendRaw(jsonStr)
}

Escape::
{
    Tooltip_Hide()
}
