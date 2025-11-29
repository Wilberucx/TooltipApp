; ================================================================
; Test 2: Ventanas con Items (listas de elementos)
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
; Test 2.1: Ventana grande con pestañas y lista
; ================================================================
F1:: {
    json := '
    (
    {
        "show": true,
        "id": "test_tabs",
        "title": "Menú Principal con Pestañas",
        "items": [
            {"key": "1", "description": "Archivo - Abrir, Guardar, Cerrar"},
            {"key": "2", "description": "Edición - Copiar, Pegar, Cortar"},
            {"key": "3", "description": "Ver - Zoom, Pantalla completa"},
            {"key": "4", "description": "Herramientas - Opciones, Configuración"},
            {"key": "5", "description": "Ayuda - Documentación, Acerca de"}
        ],
        "navigation": ["TAB: Siguiente", "SHIFT+TAB: Anterior", "ESC: Salir"],
        "layout": {
            "mode": "list",
            "columns": 1
        },
        "position": {
            "anchor": "center"
        },
        "style": {
            "background": "#1e1e1e",
            "text": "#ffffff",
            "accent_options": "#61dafb",
            "accent_navigation": "#2d2d2d",
            "navigation_text": "#888888",
            "max_width": 600,
            "padding": [20, 16, 20, 16]
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 2.1: Ventana con pestañas y lista"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 2.2: Ventanas en esquinas con lista A-Z
; ================================================================
F2:: {
    ; Generar items de A a Z
    items := []
    Loop 26 {
        letter := Chr(64 + A_Index)  ; A=65, B=66, etc.
        items.Push('{"key": "' . letter . '", "description": "Acción ' . letter . '"}')
    }
    itemsJson := "[" . ArrayJoin(items, ",") . "]"
    
    ; Esquina superior izquierda
    json1 := '
    (
    {
        "show": true,
        "id": "list_tl",
        "title": "Lista A-Z (Top Left)",
        "items": ' . itemsJson . ',
        "layout": {"mode": "list"},
        "position": {"anchor": "top_left"},
        "style": {
            "background": "#2d1f3f",
            "text": "#ffffff",
            "accent_options": "#9b59b6",
            "max_width": 300,
            "max_height": 500
        },
        "timeout_ms": 0
    }
    )'
    
    ; Esquina superior derecha
    json2 := '
    (
    {
        "show": true,
        "id": "list_tr",
        "title": "Lista A-Z (Top Right)",
        "items": ' . itemsJson . ',
        "layout": {"mode": "list"},
        "position": {"anchor": "top_right"},
        "style": {
            "background": "#1f3f2d",
            "text": "#ffffff",
            "accent_options": "#27ae60",
            "max_width": 300,
            "max_height": 500
        },
        "timeout_ms": 0
    }
    )'
    
    ; Esquina inferior izquierda
    json3 := '
    (
    {
        "show": true,
        "id": "list_bl",
        "title": "Lista A-Z (Bottom Left)",
        "items": ' . itemsJson . ',
        "layout": {"mode": "list"},
        "position": {"anchor": "bottom_left"},
        "style": {
            "background": "#3f2d1f",
            "text": "#ffffff",
            "accent_options": "#e67e22",
            "max_width": 300,
            "max_height": 500
        },
        "timeout_ms": 0
    }
    )'
    
    ; Esquina inferior derecha
    json4 := '
    (
    {
        "show": true,
        "id": "list_br",
        "title": "Lista A-Z (Bottom Right)",
        "items": ' . itemsJson . ',
        "layout": {"mode": "list"},
        "position": {"anchor": "bottom_right"},
        "style": {
            "background": "#1f2d3f",
            "text": "#ffffff",
            "accent_options": "#3498db",
            "max_width": 300,
            "max_height": 500
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json1)
    SendToTooltip(json2)
    SendToTooltip(json3)
    SendToTooltip(json4)
    
    ToolTip "Test 2.2: Listas A-Z en todas las esquinas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 2.3: Mini ventanas tipo píldoras (secuenciales)
; ================================================================
F3:: {
    ; Primera píldora
    json1 := '
    (
    {
        "show": true,
        "id": "pill_1",
        "content": "NVIM",
        "position": {"anchor": "bottom_right", "offset_x": -20, "offset_y": -20},
        "style": {
            "background": "#98c379",
            "text": "#282c34",
            "border": "#98c379",
            "border_thickness": 2,
            "corner_radius": 20,
            "padding": [16, 8, 16, 8],
            "item_font_size": 14
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json1)
    Sleep 1000
    
    ; Segunda píldora
    json2 := '
    (
    {
        "show": true,
        "id": "pill_2",
        "content": "EXCEL",
        "position": {"anchor": "bottom_right", "offset_x": -20, "offset_y": -70},
        "style": {
            "background": "#61afef",
            "text": "#282c34",
            "border": "#61afef",
            "border_thickness": 2,
            "corner_radius": 20,
            "padding": [16, 8, 16, 8],
            "item_font_size": 14
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json2)
    Sleep 1000
    
    ; Mostrar la primera nuevamente (test de que no colapsa)
    SendToTooltip(json1)
    
    ToolTip "Test 2.3: Píldoras secuenciales (pill_1 mostrada de nuevo)"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 2.4: Grid layout con items
; ================================================================
F4:: {
    json := '
    (
    {
        "show": true,
        "id": "test_grid",
        "title": "Leader Menu (Grid Layout)",
        "items": [
            {"key": "a", "description": "Action A"},
            {"key": "b", "description": "Action B"},
            {"key": "c", "description": "Action C"},
            {"key": "d", "description": "Action D"},
            {"key": "e", "description": "Action E"},
            {"key": "f", "description": "Action F"},
            {"key": "g", "description": "Action G"},
            {"key": "h", "description": "Action H"}
        ],
        "navigation": ["ESC: Exit", "BACKSPACE: Back"],
        "layout": {
            "mode": "grid",
            "columns": 4
        },
        "position": {
            "anchor": "bottom_center"
        },
        "style": {
            "background": "#1e1e1e",
            "text": "#ffffff",
            "accent_options": "#dbd6b9",
            "accent_navigation": "#2d2d2d"
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 2.4: Grid layout con 4 columnas"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Test 2.5: Items con colores personalizados
; ================================================================
F5:: {
    json := '
    (
    {
        "show": true,
        "id": "test_colors",
        "title": "Items con Colores Personalizados",
        "items": [
            {"key": "R", "description": "Rojo", "color": "#e74c3c"},
            {"key": "G", "description": "Verde", "color": "#2ecc71"},
            {"key": "B", "description": "Azul", "color": "#3498db"},
            {"key": "Y", "description": "Amarillo", "color": "#f39c12"},
            {"key": "P", "description": "Púrpura", "color": "#9b59b6"},
            {"key": "C", "description": "Cian", "color": "#1abc9c"}
        ],
        "layout": {"mode": "list"},
        "position": {"anchor": "center"},
        "style": {
            "background": "#2c3e50",
            "text": "#ecf0f1"
        },
        "timeout_ms": 0
    }
    )'
    
    SendToTooltip(json)
    ToolTip "Test 2.5: Items con colores personalizados"
    SetTimer () => ToolTip(), -2000
}

; ================================================================
; Cerrar todas las ventanas de prueba
; ================================================================
F8:: {
    ids := ["test_tabs", "list_tl", "list_tr", "list_bl", "list_br", 
            "pill_1", "pill_2", "test_grid", "test_colors"]
    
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
; Función auxiliar para unir arrays
; ================================================================
ArrayJoin(arr, separator) {
    result := ""
    for index, value in arr {
        result .= value
        if (index < arr.Length)
            result .= separator
    }
    return result
}

; ================================================================
; Ayuda
; ================================================================
F12:: {
    help := "
    (
    TEST 2: ITEMS Y LISTAS
    
    F1  - Ventana grande con pestañas y lista
    F2  - Listas A-Z en todas las esquinas
    F3  - Mini píldoras secuenciales
    F4  - Grid layout con 4 columnas
    F5  - Items con colores personalizados
    F8  - Cerrar todas las ventanas
    
    F12 - Mostrar esta ayuda
    ESC - Salir del script
    )"
    
    MsgBox help, "Ayuda - Test de Items"
}

Esc::ExitApp
