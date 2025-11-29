$pipeName = "TooltipPipe"

function Send-ToPipe($json) {
    try {
        $npipeClient = new-object System.IO.Pipes.NamedPipeClientStream(".", $pipeName, [System.IO.Pipes.PipeDirection]::Out)
        $npipeClient.Connect(1000)
        $writer = new-object System.IO.StreamWriter($npipeClient)
        $writer.Write($json)
        $writer.Flush()
        $npipeClient.Close()
        Write-Host "Sent command successfully"
    }
    catch {
        Write-Host "Error sending command: $_"
    }
}

$json1 = '{"show": true, "id": "corner_tl", "title": "Top Left", "content": "Esquina\nSuperior\nIzquierda", "position": {"anchor": "top_left"}, "style": {"background": "#5f2d2d"}, "timeout_ms": 0}'
$json2 = '{"show": true, "id": "corner_tr", "title": "Top Right", "content": "Esquina\nSuperior\nDerecha", "position": {"anchor": "top_right"}, "style": {"background": "#2d5f5f"}, "timeout_ms": 0}'
$json3 = '{"show": true, "id": "corner_bl", "title": "Bottom Left", "content": "Esquina\nInferior\nIzquierda", "position": {"anchor": "bottom_left"}, "style": {"background": "#5f5f2d"}, "timeout_ms": 0}'
$json4 = '{"show": true, "id": "corner_br", "title": "Bottom Right", "content": "Esquina\nInferior\nDerecha", "position": {"anchor": "bottom_right"}, "style": {"background": "#5f2d5f"}, "timeout_ms": 0}'

Write-Host "Sending Top Left..."
Send-ToPipe $json1
Start-Sleep -Milliseconds 200

Write-Host "Sending Top Right..."
Send-ToPipe $json2
Start-Sleep -Milliseconds 200

Write-Host "Sending Bottom Left..."
Send-ToPipe $json3
Start-Sleep -Milliseconds 200

Write-Host "Sending Bottom Right..."
Send-ToPipe $json4
