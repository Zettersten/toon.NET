# Toon.NET Benchmark Runner Script (PowerShell)
# Usage: .\run-benchmarks.ps1 [filter] [options]

param(
    [string]$Filter = "*",
    [string]$Config = "Release",
    [switch]$Help
)

if ($Help) {
    Write-Host @"
Toon.NET Benchmark Runner

Usage: .\run-benchmarks.ps1 [options]

Options:
  -Filter <pattern>     Filter benchmarks to run (default: *)
  -Config <config>      Build configuration (default: Release)
  -Help                 Show this help message

Examples:
  .\run-benchmarks.ps1
  .\run-benchmarks.ps1 -Filter "*Primitives*"
  .\run-benchmarks.ps1 -Filter "*Comparison*" -Config Release

"@
    exit 0
}

$ScriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$ProjectDir = Join-Path $ScriptDir "Toon.Benchmarks"

Write-Host "======================================"
Write-Host "   Toon.NET Benchmark Suite Runner   "
Write-Host "======================================"
Write-Host ""

Write-Host "Configuration: $Config"
Write-Host "Filter: $Filter"
Write-Host ""

# Build the project
Write-Host "Building benchmark project..."
dotnet build $ProjectDir -c $Config --nologo

if ($LASTEXITCODE -ne 0) {
    Write-Error "Build failed!"
    exit $LASTEXITCODE
}

Write-Host ""
Write-Host "Starting benchmarks..."
Write-Host "======================================"
Write-Host ""

# Run benchmarks
Push-Location $ProjectDir
try {
    $additionalArgs = $args
    dotnet run -c $Config --no-build -- --filter $Filter @additionalArgs
    
    if ($LASTEXITCODE -ne 0) {
        Write-Error "Benchmarks failed!"
        exit $LASTEXITCODE
    }
}
finally {
    Pop-Location
}

Write-Host ""
Write-Host "======================================"
Write-Host "Benchmarks complete!"
Write-Host "Results saved to: $ProjectDir\BenchmarkDotNet.Artifacts"
Write-Host ""
