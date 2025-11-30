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

# Test 2.1: List with Tabs
$json1 = '{"show": true, "id": "test_tabs", "title": "Menu Tabs", "items": [{"key": "1", "description": "File"}, {"key": "2", "description": "Edit"}, {"key": "3", "description": "View"}], "layout": {"mode": "list"}, "position": {"anchor": "center"}, "style": {"background": "#1e1e1e", "text": "#ffffff"}, "timeout_ms": 3000}'

# Test 2.4: Grid Layout
$json2 = '{"show": true, "id": "test_grid", "title": "Grid Menu", "items": [{"key": "A", "description": "Action A"}, {"key": "B", "description": "Action B"}, {"key": "C", "description": "Action C"}, {"key": "D", "description": "Action D"}], "layout": {"mode": "grid", "columns": 2}, "position": {"anchor": "bottom_center"}, "style": {"background": "#1e1e1e", "text": "#ffffff"}, "timeout_ms": 3000}'

# Test 2.5: Custom Colors
$json3 = '{"show": true, "id": "test_colors", "title": "Colors", "items": [{"key": "R", "description": "Red", "color": "#ff0000"}, {"key": "G", "description": "Green", "color": "#00ff00"}], "layout": {"mode": "list"}, "position": {"anchor": "top_center"}, "style": {"background": "#2c3e50", "text": "#ecf0f1"}, "timeout_ms": 3000}'

Write-Host "Testing List Layout..."
Send-ToPipe $json1
Start-Sleep -Seconds 2

Write-Host "Testing Grid Layout..."
Send-ToPipe $json2
Start-Sleep -Seconds 2

Write-Host "Testing Custom Colors..."
Send-ToPipe $json3
