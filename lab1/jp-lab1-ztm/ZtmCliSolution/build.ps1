# Zadanie 9: Skrypt uruchamiajacy Cake build
# Uzycie: .\build.ps1 [target] [configuration]
# Przyklady:
#   .\build.ps1
#   .\build.ps1 -Target Full
#   .\build.ps1 -Target CI
#   .\build.ps1 -Target Test -Configuration Debug

[CmdletBinding()]
Param(
    [string]$Target = "Default",
    [string]$Configuration = "Release",
    [switch]$SkipToolCheck
)

$ErrorActionPreference = "Stop"

# Kolory
function Write-Success { Write-Host $args -ForegroundColor Green }
function Write-Info { Write-Host $args -ForegroundColor Cyan }
function Write-Warning { Write-Host $args -ForegroundColor Yellow }

Write-Info "================================================"
Write-Info "  ZTM CLI - Cake Build Script"
Write-Info "  Zadanie 9: Pipeline Build"
Write-Info "================================================"
Write-Info ""

# Sprawdz czy Cake.Tool jest zainstalowane
if (-not $SkipToolCheck) {
    Write-Info "Checking for Cake.Tool..."
    
    $cakeInstalled = dotnet tool list -g | Select-String "cake.tool"
    
    if (-not $cakeInstalled) {
        Write-Warning "Cake.Tool not found. Installing..."
        dotnet tool install -g Cake.Tool
        
        if ($LASTEXITCODE -ne 0) {
            Write-Error "Failed to install Cake.Tool"
            exit 1
        }
        
        Write-Success "Cake.Tool installed successfully"
    } else {
        Write-Success "Cake.Tool is already installed"
    }
    Write-Info ""
}

# Uruchom Cake
Write-Info "Running Cake build..."
Write-Info "Target: $Target"
Write-Info "Configuration: $Configuration"
Write-Info ""

$cakeArgs = @(
    "build.cake",
    "--target=$Target",
    "--configuration=$Configuration",
    "--verbosity=normal"
)

dotnet cake @cakeArgs

if ($LASTEXITCODE -eq 0) {
    Write-Success ""
    Write-Success "================================================"
    Write-Success "  Build completed successfully!"
    Write-Success "================================================"
} else {
    Write-Host "Build failed with exit code $LASTEXITCODE" -ForegroundColor Red
    exit $LASTEXITCODE
}
