; ================================================================
; Test 3: Animaciones y Efectos
; ================================================================

#Requires AutoHotkey v2.0

; Ruta al ejecutable de TooltipApp
TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"

; Iniciar TooltipApp si no está corriendo
if !ProcessExist("TooltipApp.exe") {
    Run TooltipAppPath
    Sleep 1000
}

; ================================================================
; Test 3.1: Animación Fade
; ================================================================
F1:: {
    json := '
    (
    {
        "show": true,
        "id": "anim_fade",
        "title": "Fade Animation",
        "content": "Esta ventana aparece\ncon animación de fade",
        "position": {"anchor": "center"},
        "animation": {
            "type": "fade",
            "duration_ms": 500,
            "easing": "ease_out"
        },
        "style": {
            "background": "#34495e",
            "text": "#ecf0f1"
        },
        "timeout_ms": 3000
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 3.1: Animación Fade"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 3.2: Animación Slide Up
; ================================================================
F2:: {
    json := '
    (
    {
        "show": true,
        "id": "anim_slide_up",
        "title": "Slide Up Animation",
        "content": "Esta ventana desliza\nhacia arriba",
        "position": {"anchor": "bottom_center"},
        "animation": {
            "type": "slide_up",
            "duration_ms": 400,
            "easing": "ease_out"
        },
        "style": {
            "background": "#16a085",
            "text": "#ffffff"
        },
        "timeout_ms": 3000
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 3.2: Animación Slide Up"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 3.3: Animación Slide Left
; ================================================================
F3:: {
    json := '
    (
    {
        "show": true,
        "id": "anim_slide_left",
        "title": "Slide Left",
        "content": "Desliza desde la derecha",
        "position": {"anchor": "center_right"},
        "animation": {
            "type": "slide_left",
            "duration_ms": 400,
            "easing": "ease_out"
        },
        "style": {
            "background": "#e74c3c",
            "text": "#ffffff"
        },
        "timeout_ms": 3000
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 3.3: Animación Slide Left"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 3.4: Animación Bounce
; ================================================================
F4:: {
    json := '
    (
    {
        "show": true,
        "id": "anim_bounce",
        "title": "Bounce Effect",
        "content": "Animación con efecto bounce",
        "position": {"anchor": "top_center"},
        "animation": {
            "type": "fade",
            "duration_ms": 600,
            "easing": "bounce"
        },
        "style": {
            "background": "#f39c12",
            "text": "#2c3e50"
        },
        "timeout_ms": 3000
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 3.4: Animación Bounce"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 3.5: Múltiples ventanas con diferentes animaciones
; ================================================================
F5:: {
    ; Fade en centro
    json1 := '{"show": true, "id": "multi_1", "content": "Fade", "position": {"anchor": "center"}, "animation": {"type": "fade", "duration_ms": 300}, "style": {"background": "#3498db"}, "timeout_ms": 4000}'
    
    ; Slide up en bottom
    json2 := '{"show": true, "id": "multi_2", "content": "Slide Up", "position": {"anchor": "bottom_center", "offset_y": -100}, "animation": {"type": "slide_up", "duration_ms": 300}, "style": {"background": "#2ecc71"}, "timeout_ms": 4000}'
    
    ; Slide left en right
    json3 := '{"show": true, "id": "multi_3", "content": "Slide Left", "position": {"anchor": "center_right"}, "animation": {"type": "slide_left", "duration_ms": 300}, "style": {"background": "#e74c3c"}, "timeout_ms": 4000}'
    
    ; Slide right en left
    json4 := '{"show": true, "id": "multi_4", "content": "Slide Right", "position": {"anchor": "center_left"}, "animation": {"type": "slide_right", "duration_ms": 300}, "style": {"background": "#9b59b6"}, "timeout_ms": 4000}'
    
    SendToTooltip(json1)
    Sleep 200
    SendToTooltip(json2)
    Sleep 200
    SendToTooltip(json3)
    Sleep 200
    SendToTooltip(json4)
    
    ToolTip "Test 3.5: Múltiples animaciones simultáneas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Cerrar todas las ventanas
; ================================================================
F8:: {
    ids := ["anim_fade", "anim_slide_up", "anim_slide_left", "anim_bounce",
            "multi_1", "multi_2", "multi_3", "multi_4"]
    
    for id in ids {
        json := '{"show": false, "id": "' . id . '"}'
        SendToTooltip(json)
    }
    
    ToolTip "Todas las ventanas cerradas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Función auxiliar
; ================================================================
SendToTooltip(json) {
    pipe := "\\.\pipe\TooltipPipe"
    
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        file.Write(json)
        file.Close()
    } catch as err {
        MsgBox "Error al enviar comando: " . err.Message
    }
}

; ================================================================
; Ayuda
; ================================================================
F12:: {
    help := "
    (
    TEST 3: ANIMACIONES
    
    F1  - Animación Fade
    F2  - Animación Slide Up
    F3  - Animación Slide Left
    F4  - Animación Bounce
    F5  - Múltiples animaciones simultáneas
    F8  - Cerrar todas las ventanas
    
    F12 - Mostrar esta ayuda
    ESC - Salir del script
    )"
    
    MsgBox help, "Ayuda - Test de Animaciones"
}

Esc::ExitApp
