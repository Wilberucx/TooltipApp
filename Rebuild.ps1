# Rebuild TooltipApp Helper Script
# Cierra TooltipApp y reconstruye el proyecto

Write-Host "Cerrando TooltipApp..." -ForegroundColor Yellow
Get-Process -Name "TooltipApp" -ErrorAction SilentlyContinue | Stop-Process -Force
Start-Sleep -Milliseconds 500

Write-Host "Compilando TooltipApp..." -ForegroundColor Cyan
dotnet build --configuration Debug

if ($LASTEXITCODE -eq 0) {
    Write-Host "`n✅ Build exitoso!" -ForegroundColor Green
    Write-Host "Ahora puedes ejecutar los tests:" -ForegroundColor White
    Write-Host "  .\test\Test_Positions.ahk" -ForegroundColor Gray
} else {
    Write-Host "`n❌ Build falló" -ForegroundColor Red
}
