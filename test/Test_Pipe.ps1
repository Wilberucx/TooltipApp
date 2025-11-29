# Script PowerShell para probar el pipe directamente
$json = '{"show": true, "id": "test_ps", "title": "PowerShell Test", "content": "Funciona!", "timeout_ms": 5000}'

try {
    $pipe = New-Object System.IO.Pipes.NamedPipeClientStream(".", "TooltipPipe", [System.IO.Pipes.PipeDirection]::Out)
    $pipe.Connect(2000)  # 2 second timeout
    
    $writer = New-Object System.IO.StreamWriter($pipe)
    $writer.AutoFlush = $true
    $writer.WriteLine($json)
    $writer.Dispose()
    $pipe.Dispose()
    
    Write-Host "✅ Comando enviado exitosamente" -ForegroundColor Green
    Write-Host "¿Ves la ventana tooltip?" -ForegroundColor Yellow
} catch {
    Write-Host "❌ ERROR: $($_.Exception.Message)" -ForegroundColor Red
}
