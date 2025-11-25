Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  Test ZtmCli - Zadania 8 i 9" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

$ztmcliInstalled = dotnet tool list -g | Select-String "ztmcli"
if (-not $ztmcliInstalled) {
    Write-Host "Blad: ztmcli nie jest zainstalowane" -ForegroundColor Red
    Write-Host "Uruchom: .\build.ps1 -Target CI" -ForegroundColor Yellow
    exit 1
}

Write-Host "[OK] ztmcli jest zainstalowane" -ForegroundColor Green
Write-Host ""

$sampleFile = Join-Path $PSScriptRoot "..\docs\sample_data.json"
if (-not (Test-Path $sampleFile)) {
    Write-Host "Blad: Nie znaleziono pliku sample_data.json" -ForegroundColor Red
    exit 1
}

Write-Host "[OK] Plik z przykladowymi danymi istnieje" -ForegroundColor Green
Write-Host ""

Write-Host "Uruchamianie HTTP servera na porcie 8080..." -ForegroundColor Cyan

$serverJob = Start-Job -ScriptBlock {
    param($docsPath)
    
    $http = [System.Net.HttpListener]::new()
    $http.Prefixes.Add("http://localhost:8080/")
    $http.Start()
    
    Write-Host "HTTP Server started on http://localhost:8080/"
    
    while ($http.IsListening) {
        $context = $http.GetContext()
        $response = $context.Response
        
        if ($context.Request.Url.AbsolutePath -eq "/sample_data.json") {
            $json = Get-Content "$docsPath\sample_data.json" -Raw
            $buffer = [System.Text.Encoding]::UTF8.GetBytes($json)
            $response.ContentType = "application/json"
            $response.ContentLength64 = $buffer.Length
            $response.OutputStream.Write($buffer, 0, $buffer.Length)
        } else {
            $response.StatusCode = 404
        }
        
        $response.Close()
    }
} -ArgumentList (Split-Path $sampleFile -Parent)

Start-Sleep -Seconds 2

Write-Host "[OK] HTTP server uruchomiony" -ForegroundColor Green
Write-Host ""

Write-Host "========================================" -ForegroundColor Yellow
Write-Host "Test 1: Podstawowe uzycie (przystanek 2019)" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
ztmcli --stop 2019 --url "http://localhost:8080/sample_data.json"
Write-Host ""

Write-Host "========================================" -ForegroundColor Yellow
Write-Host "Test 2: Z limitem (--limit 3)" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
ztmcli --stop 2019 --url "http://localhost:8080/sample_data.json" --limit 3
Write-Host ""

Write-Host "========================================" -ForegroundColor Yellow
Write-Host "Test 3: Inny przystanek (3015)" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
ztmcli --stop 3015 --url "http://localhost:8080/sample_data.json"
Write-Host ""

Write-Host "========================================" -ForegroundColor Yellow
Write-Host "Test 4: Ze zmienna srodowiskowa ZTM_URL" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Yellow
$env:ZTM_URL = "http://localhost:8080/sample_data.json"
ztmcli --stop 2019 --limit 5
Write-Host ""

Write-Host "Zatrzymywanie HTTP servera..." -ForegroundColor Cyan
Stop-Job $serverJob
Remove-Job $serverJob

Write-Host ""
Write-Host "========================================" -ForegroundColor Green
Write-Host "  Wszystkie testy zakonczone!" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Green
