; Test simple para depurar Test 4
#Requires AutoHotkey v2.0

TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"

; Iniciar TooltipApp
if !ProcessExist("TooltipApp.exe") {
    Run TooltipAppPath
    Sleep 2000
}

; Test 4: 4 ventanas en esquinas
F4:: {
    MsgBox "Enviando 4 ventanas en esquinas..."
    
    ; Esquina superior izquierda
    json1 := '{"show": true, "id": "corner_tl", "title": "Top Left", "content": "TL", "position": {"anchor": "top_left"}, "style": {"background": "#ff0000"}, "timeout_ms": 0}'
    SendToTooltip(json1)
    Sleep 200
    
    ; Esquina superior derecha
    json2 := '{"show": true, "id": "corner_tr", "title": "Top Right", "content": "TR", "position": {"anchor": "top_right"}, "style": {"background": "#00ff00"}, "timeout_ms": 0}'
    SendToTooltip(json2)
    Sleep 200
    
    ; Esquina inferior izquierda
    json3 := '{"show": true, "id": "corner_bl", "title": "Bottom Left", "content": "BL", "position": {"anchor": "bottom_left"}, "style": {"background": "#0000ff"}, "timeout_ms": 0}'
    SendToTooltip(json3)
    Sleep 200
    
    ; Esquina inferior derecha
    json4 := '{"show": true, "id": "corner_br", "title": "Bottom Right", "content": "BR", "position": {"anchor": "bottom_right"}, "style": {"background": "#ffff00"}, "timeout_ms": 0}'
    SendToTooltip(json4)
    
    MsgBox "4 ventanas enviadas. ¿Las ves todas?"
}

; Cerrar con delay
F8:: {
    MsgBox "Cerrando ventanas con delay..."
    
    ids := ["corner_tl", "corner_tr", "corner_bl", "corner_br"]
    
    for id in ids {
        json := '{"show": false, "id": "' . id . '"}'
        SendToTooltip(json)
        Sleep 200  ; Delay entre cada cierre
    }
    
    MsgBox "Comandos de cierre enviados"
}

; Cerrar SIN animación (inmediato)
F9:: {
    MsgBox "Cerrando ventanas SIN animación..."
    
    ; Matar el proceso directamente para forzar limpieza
    if ProcessExist("TooltipApp.exe") {
        ProcessClose("TooltipApp.exe")
        Sleep 500
        Run TooltipAppPath
        Sleep 2000
        MsgBox "TooltipApp reiniciado"
    }
}

SendToTooltip(json) {
    pipe := "\\.\pipe\TooltipPipe"
    
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        if !file {
            MsgBox "ERROR: No se pudo abrir el pipe"
            return
        }
        file.Write(json)
        file.Close()
    } catch as err {
        MsgBox "ERROR: " . err.Message
    }
}

F12:: {
    MsgBox "
    (
    TEST 4 ESPECÍFICO
    
    F4 - Mostrar 4 ventanas (con delay)
    F8 - Cerrar con delay
    F9 - Reiniciar TooltipApp
    
    F12 - Ayuda
    ESC - Salir
    )"
}

Esc::ExitApp
