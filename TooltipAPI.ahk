; TooltipAPI.ahk
; Library for communicating with the C# TooltipApp via Named Pipes

Tooltip_Show(title, items, navigation := "", timeout := 7000) {
    jsonObj := Map()
    jsonObj["show"] := true
    jsonObj["title"] := title
    jsonObj["timeout_ms"] := timeout
    
    if (IsObject(items))
        jsonObj["items"] := items
        
    if (IsObject(navigation))
        jsonObj["navigation"] := navigation

    ; Serialize to JSON (Requires a JSON library or simple manual serialization)
    ; For this example, we'll assume a global JSON.Dump or similar, 
    ; OR we construct the string manually for simplicity if no lib is present.
    
    jsonStr := Tooltip_Serialize(jsonObj)
    Tooltip_SendRaw(jsonStr)
}

Tooltip_Hide() {
    Tooltip_SendRaw('{"show": false}')
}

Tooltip_SendRaw(jsonStr) {
    pipeName := "\\.\pipe\TooltipPipe"
    
    try {
        ; Open pipe for writing
        f := FileOpen(pipeName, "w", "UTF-8")
        if !f {
            MsgBox "Failed to open pipe: " . pipeName
            return false
        }
        f.Write(jsonStr)
        f.Close()
        return true
    } catch as err {
        MsgBox "Pipe Error: " . err.Message
        return false
    }
}

; Simple JSON serializer for basic maps/arrays needed for this tool
Tooltip_Serialize(obj) {
    if (Type(obj) = "String")
        return '"' . StrReplace(StrReplace(obj, "\", "\\"), '"', '\"') . '"'
    else if (Type(obj) = "Integer" || Type(obj) = "Float")
        return obj
    else if (Type(obj) = "Boolean")
        return obj ? "true" : "false"
    else if (Type(obj) = "Array") {
        s := "["
        for i, v in obj {
            s .= (i > 1 ? "," : "") . Tooltip_Serialize(v)
        }
        return s . "]"
    }
    else if (Type(obj) = "Map") {
        s := "{"
        first := true
        for k, v in obj {
            if !first
                s .= ","
            s .= '"' . k . '":' . Tooltip_Serialize(v)
            first := false
        }
        return s . "}"
    }
    return "null"
}
