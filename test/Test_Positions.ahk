; ================================================================
; Test 1: Ventanas en diferentes posiciones y tamaños
; ================================================================

#Requires AutoHotkey v2.0

; Ruta al ejecutable de TooltipApp
; TooltipAppPath := A_ScriptDir . "\..\bin\Debug\net9.0-windows\TooltipApp.exe"
;
; ; Iniciar TooltipApp si no está corriendo
; if !ProcessExist("TooltipApp.exe") {
;     Run TooltipAppPath
;     Sleep 1000
; }

; ================================================================
; Test 1.1: Ventana cuadrada en el centro
; ================================================================
F1:: {
    json := '
    (
    {
        "show": true,
        "id": "test_square",
        "title": "Ventana Cuadrada",
        "content": "Esta es una ventana\ncuadrada en el centro\nde la pantalla",
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "#2d2d2d",
            "text": "#ffffff",
            "max_width": 300,
            "max_height": 300
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 1.1: Ventana cuadrada en centro"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.2: Ventana rectangular horizontal en el centro
; ================================================================
F2:: {
    json := '
    (
    {
        "show": true,
        "id": "test_horizontal",
        "title": "Ventana Rectangular Horizontal",
        "content": "Esta es una ventana rectangular horizontal en el centro de la pantalla",
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "#1e3a5f",
            "text": "#ffffff",
            "max_width": 600,
            "max_height": 150
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 1.2: Ventana rectangular horizontal"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.3: Ventana rectangular vertical en el centro
; ================================================================
F3:: {
    json := '
    (
    {
        "show": true,
        "id": "test_vertical",
        "title": "Vertical",
        "content": "Ventana\nrectangular\nvertical\nen el\ncentro\nde la\npantalla",
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "#2d5f2d",
            "text": "#ffffff",
            "max_width": 200,
            "max_height": 400
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 1.3: Ventana rectangular vertical"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.4: Ventanas en cada esquina (todas al mismo tiempo)
; ================================================================
F4:: {
    ; Esquina superior izquierda
    json1 := '{"show": true, "id": "corner_tl", "title": "Top Left", "content": "Esquina\nSuperior\nIzquierda", "position": {"anchor": "top_left"}, "style": {"background": "#5f2d2d"}, "timeout_ms": 0}'
    
    ; Esquina superior derecha
    json2 := '{"show": true, "id": "corner_tr", "title": "Top Right", "content": "Esquina\nSuperior\nDerecha", "position": {"anchor": "top_right"}, "style": {"background": "#2d5f5f"}, "timeout_ms": 0}'
    
    ; Esquina inferior izquierda
    json3 := '{"show": true, "id": "corner_bl", "title": "Bottom Left", "content": "Esquina\nInferior\nIzquierda", "position": {"anchor": "bottom_left"}, "style": {"background": "#5f5f2d"}, "timeout_ms": 0}'
    
    ; Esquina inferior derecha
    json4 := '{"show": true, "id": "corner_br", "title": "Bottom Right", "content": "Esquina\nInferior\nDerecha", "position": {"anchor": "bottom_right"}, "style": {"background": "#5f2d5f"}, "timeout_ms": 0}'
    
    SendToTooltip(json1)
    SendToTooltip(json2)
    SendToTooltip(json3)
    SendToTooltip(json4)
    
    ToolTip "Test 1.4: Ventanas en todas las esquinas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.5: Ventanas en esquinas apareciendo por separado
; ================================================================
F5:: {
    ; Mostrar una por una con delay
    json1 := '{"show": true, "id": "seq_tl", "title": "1", "content": "Primera", "position": {"anchor": "top_left"}, "style": {"background": "#ff6b6b"}, "timeout_ms": 0}'
    SendToTooltip(json1)
    Sleep 500
    
    json2 := '{"show": true, "id": "seq_tr", "title": "2", "content": "Segunda", "position": {"anchor": "top_right"}, "style": {"background": "#4ecdc4"}, "timeout_ms": 0}'
    SendToTooltip(json2)
    Sleep 500
    
    json3 := '{"show": true, "id": "seq_bl", "title": "3", "content": "Tercera", "position": {"anchor": "bottom_left"}, "style": {"background": "#45b7d1"}, "timeout_ms": 0}'
    SendToTooltip(json3)
    Sleep 500
    
    json4 := '{"show": true, "id": "seq_br", "title": "4", "content": "Cuarta", "position": {"anchor": "bottom_right"}, "style": {"background": "#f7b731"}, "timeout_ms": 0}'
    SendToTooltip(json4)
    
    ToolTip "Test 1.5: Ventanas apareciendo secuencialmente"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.6: Ventanas en misma esquina (test de no colapso)
; ================================================================
F6:: {
    ; Primera ventana
    json1 := '{"show": true, "id": "overlap_1", "title": "Ventana 1", "content": "Primera ventana\nen esta esquina", "position": {"anchor": "top_right"}, "style": {"background": "#e74c3c"}, "timeout_ms": 0}'
    SendToTooltip(json1)
    Sleep 1000
    
    ; Segunda ventana (misma posición, diferente ID)
    json2 := '{"show": true, "id": "overlap_2", "title": "Ventana 2", "content": "Segunda ventana\nen la MISMA esquina", "position": {"anchor": "top_right"}, "style": {"background": "#3498db"}, "timeout_ms": 0}'
    SendToTooltip(json2)
    Sleep 1000
    
    ; Llamar a la primera nuevamente para verificar que no colapsa
    SendToTooltip(json1)
    
    ToolTip "Test 1.6: Ventanas en misma posición (overlap_1 y overlap_2)"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 1.7: Ventana grande en el centro
; ================================================================
F7:: {
    json := '
    (
    {
        "show": true,
        "id": "test_large",
        "title": "Ventana Grande",
        "content": "Esta es una ventana de gran tamaño\n\nOcupa una porción significativa de la pantalla\npero no la totalidad.\n\nPuede contener mucho contenido\ny se ajustará automáticamente\nsin ocupar toda la pantalla.\n\nIdeal para mostrar información detallada\no menús extensos.",
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "#2c3e50",
            "text": "#ecf0f1",
            "max_width": 800,
            "max_height": 600,
            "padding": [24, 24, 24, 24]
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 1.7: Ventana grande en centro"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Cerrar todas las ventanas de prueba
; ================================================================
F8:: {
    ids := ["test_square", "test_horizontal", "test_vertical", 
            "corner_tl", "corner_tr", "corner_bl", "corner_br",
            "seq_tl", "seq_tr", "seq_bl", "seq_br",
            "overlap_1", "overlap_2", "test_large"]
    
    for id in ids {
        json := '{"show": false, "id": "' . id . '"}'
        SendToTooltip(json)
    }
    
    ToolTip "Todas las ventanas cerradas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Función auxiliar para enviar JSON al TooltipApp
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
    TEST 1: POSICIONES Y TAMAÑOS
    
    F1  - Ventana cuadrada en centro
    F2  - Ventana rectangular horizontal
    F3  - Ventana rectangular vertical
    F4  - Ventanas en todas las esquinas (simultáneas)
    F5  - Ventanas en esquinas (secuenciales)
    F6  - Ventanas en misma posición (test overlap)
    F7  - Ventana grande en centro
    F8  - Cerrar todas las ventanas
    
    F12 - Mostrar esta ayuda
    ESC - Salir del script
    )"
    
    MsgBox help, "Ayuda - Test de Posiciones"
}

Esc::ExitApp
