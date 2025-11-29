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

# Test ONLY Top Right
$json = '{"show": true, "id": "corner_tr", "title": "Top Right", "content": "Esquina\nSuperior\nDerecha", "position": {"anchor": "top_right"}, "style": {"background": "#2d5f5f"}, "timeout_ms": 0}'

Write-Host "Sending Top Right..."
Send-ToPipe $json
