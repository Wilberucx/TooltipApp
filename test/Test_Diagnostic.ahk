; Script de diagnóstico simple
#Requires AutoHotkey v2.0

TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"

; Iniciar TooltipApp
if !ProcessExist("TooltipApp.exe") {
    Run TooltipAppPath
    Sleep 2000
    MsgBox "TooltipApp iniciado. Presiona OK para continuar."
}

; Test simple
F1:: {
    json := '{"show": true, "id": "test1", "title": "Test Simple", "content": "Hola Mundo", "timeout_ms": 0}'
    SendToTooltip(json)
    MsgBox "Comando enviado: Test Simple"
}

; Test con 2 ventanas
F2:: {
    json1 := '{"show": true, "id": "test_a", "title": "A", "content": "Primera", "position": {"anchor": "top_left"}, "timeout_ms": 0}'
    json2 := '{"show": true, "id": "test_b", "title": "B", "content": "Segunda", "position": {"anchor": "top_right"}, "timeout_ms": 0}'
    
    SendToTooltip(json1)
    Sleep 100
    SendToTooltip(json2)
    
    MsgBox "2 comandos enviados"
}

; Test con 4 ventanas (como F4)
F3:: {
    json1 := '{"show": true, "id": "corner_tl", "title": "TL", "content": "Top Left", "position": {"anchor": "top_left"}, "timeout_ms": 0}'
    json2 := '{"show": true, "id": "corner_tr", "title": "TR", "content": "Top Right", "position": {"anchor": "top_right"}, "timeout_ms": 0}'
    json3 := '{"show": true, "id": "corner_bl", "title": "BL", "content": "Bottom Left", "position": {"anchor": "bottom_left"}, "timeout_ms": 0}'
    json4 := '{"show": true, "id": "corner_br", "title": "BR", "content": "Bottom Right", "position": {"anchor": "bottom_right"}, "timeout_ms": 0}'
    
    SendToTooltip(json1)
    Sleep 50
    SendToTooltip(json2)
    Sleep 50
    SendToTooltip(json3)
    Sleep 50
    SendToTooltip(json4)
    
    MsgBox "4 comandos enviados"
}

; Cerrar todas
F8:: {
    ids := ["test1", "test_a", "test_b", "corner_tl", "corner_tr", "corner_bl", "corner_br"]
    
    for id in ids {
        json := '{"show": false, "id": "' . id . '"}'
        SendToTooltip(json)
    }
    
    MsgBox "Comandos de cierre enviados"
}

SendToTooltip(json) {
    pipe := "\\.\pipe\TooltipPipe"
    
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        if !file {
            MsgBox "Error: No se pudo abrir el pipe"
            return
        }
        file.Write(json)
        file.Close()
    } catch as err {
        MsgBox "Error al enviar comando: " . err.Message
    }
}

F12:: {
    MsgBox "
    (
    DIAGNÓSTICO
    
    F1 - Test simple (1 ventana)
    F2 - Test 2 ventanas
    F3 - Test 4 ventanas (esquinas)
    F8 - Cerrar todas
    
    F12 - Esta ayuda
    ESC - Salir
    )"
}

Esc::ExitApp
