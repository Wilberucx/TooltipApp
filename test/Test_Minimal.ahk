; Test MÍNIMO para verificar que funciona
#Requires AutoHotkey v2.0

; Ruta al ejecutable
TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"

; Iniciar TooltipApp si no está corriendo
if !ProcessExist("TooltipApp.exe") {
    MsgBox "TooltipApp no está corriendo. Iniciando..."
    Run TooltipAppPath
    Sleep 2000
    MsgBox "TooltipApp iniciado. Ahora presiona F1 para probar."
}

; Test 1: Ventana simple
F1:: {
    json := '{"show": true, "id": "test1", "title": "TEST", "content": "Hola", "timeout_ms": 0}'
    
    pipe := "\\.\pipe\TooltipPipe"
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        if !file {
            MsgBox "ERROR: No se pudo abrir el pipe. ¿TooltipApp está corriendo?"
            return
        }
        file.Write(json)
        file.Close()
        MsgBox "Comando enviado OK. ¿Ves la ventana?"
    } catch as err {
        MsgBox "ERROR: " . err.Message . "`n`n¿TooltipApp está corriendo?"
    }
}

; Cerrar
F8:: {
    json := '{"show": false, "id": "test1"}'
    
    pipe := "\\.\pipe\TooltipPipe"
    try {
        file := FileOpen(pipe, "w", "UTF-8")
        file.Write(json)
        file.Close()
        MsgBox "Cierre enviado OK"
    } catch as err {
        MsgBox "ERROR: " . err.Message
    }
}

F12:: {
    MsgBox "
    (
    TEST MÍNIMO
    
    F1  - Mostrar tooltip simple
    F8  - Cerrar tooltip
    F12 - Ayuda
    ESC - Salir
    )"
}

Esc::ExitApp
