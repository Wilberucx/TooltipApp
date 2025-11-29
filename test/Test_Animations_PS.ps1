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

# Test 3.1: Fade
$json1 = '{"show": true, "id": "anim_fade", "title": "Fade Animation", "content": "Fade In", "position": {"anchor": "center"}, "animation": {"type": "fade", "duration_ms": 500, "easing": "ease_out"}, "style": {"background": "#34495e"}, "timeout_ms": 2000}'

# Test 3.2: Slide Up
$json2 = '{"show": true, "id": "anim_slide_up", "title": "Slide Up", "content": "Slide Up", "position": {"anchor": "bottom_center"}, "animation": {"type": "slide_up", "duration_ms": 400, "easing": "ease_out"}, "style": {"background": "#16a085"}, "timeout_ms": 2000}'

# Test 3.3: Slide Left
$json3 = '{"show": true, "id": "anim_slide_left", "title": "Slide Left", "content": "Slide Left", "position": {"anchor": "center_right"}, "animation": {"type": "slide_left", "duration_ms": 400, "easing": "ease_out"}, "style": {"background": "#e74c3c"}, "timeout_ms": 2000}'

Write-Host "Testing Fade..."
Send-ToPipe $json1
Start-Sleep -Seconds 2

Write-Host "Testing Slide Up..."
Send-ToPipe $json2
Start-Sleep -Seconds 2

Write-Host "Testing Slide Left..."
Send-ToPipe $json3
