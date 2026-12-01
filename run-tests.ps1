param(
    [string]$Filter = "",
    [string]$Browser = "",
    [switch]$NoOpen
)

$ErrorActionPreference = "Stop"
$repoRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $repoRoot "QuanLySanBai.Tests\QuanLySanBai.Tests.csproj"
$configPath = Join-Path $repoRoot "QuanLySanBai.Tests\Config\appsettings.json"
$cfg = Get-Content $configPath -Raw | ConvertFrom-Json
$baseUrl = if ($env:TEST_BASE_URL) { $env:TEST_BASE_URL.TrimEnd('/') } else { $cfg.BaseUrl.TrimEnd('/') }

Write-Host "[1/5] Kiem tra web song: $baseUrl/Courts" -ForegroundColor Cyan
try {
    $resp = Invoke-WebRequest -Uri "$baseUrl/Courts" -TimeoutSec 15 -UseBasicParsing
    if ($resp.StatusCode -ne 200) {
        Write-Error "BLOCKED: Web tra ve HTTP $($resp.StatusCode)"
        exit 2
    }
    Write-Host "      Web ONLINE (HTTP 200)" -ForegroundColor Green
} catch {
    Write-Error "BLOCKED: Khong ket noi duoc web $baseUrl/Courts ($($_.Exception.Message))"
    exit 2
}

if ($Browser) { $env:TEST_BROWSER = $Browser }
$env:TEST_REPORTS_ROOT = Join-Path $repoRoot "reports"

Write-Host "[2/5] Build QuanLySanBai.Tests..." -ForegroundColor Cyan
dotnet build $project -c Release
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "[3/5] Chay kiem thu va xuat TRX..." -ForegroundColor Cyan
$trxDir = Join-Path $repoRoot "TestResults\lab8"
New-Item -ItemType Directory -Force -Path $trxDir | Out-Null
$trxName = "ketqua_$(Get-Date -Format 'yyyyMMdd_HHmmss').trx"

$testArgs = @(
    "test", $project,
    "-c", "Release",
    "--no-build",
    "--logger", "trx;LogFileName=$trxName",
    "--results-directory", $trxDir
)
if (-not [string]::IsNullOrWhiteSpace($Filter)) {
    $testArgs += @("--filter", $Filter)
}

& dotnet @testArgs
$testExit = $LASTEXITCODE

Write-Host "[4/5] Dong bo file TRX vao thu muc bao cao moi nhat..." -ForegroundColor Cyan
$reportsRoot = Join-Path $repoRoot "reports"
$latestRun = Get-ChildItem -Path $reportsRoot -Directory | Sort-Object Name -Descending | Select-Object -First 1
if ($latestRun) {
    $trxFull = Join-Path $trxDir $trxName
    if (Test-Path $trxFull) {
        Copy-Item $trxFull -Destination (Join-Path $latestRun.FullName $trxName) -Force
    }
    $zipPath = Join-Path $reportsRoot "BaoCao_Lab8_$($latestRun.Name).zip"
    if (Test-Path $zipPath) { Remove-Item $zipPath -Force }
    Compress-Archive -Path $latestRun.FullName -DestinationPath $zipPath -Force

    $html = Get-ChildItem -Path $latestRun.FullName -Filter "BaoCao_Lab8_*.html" | Select-Object -First 1
    $xlsx = Get-ChildItem -Path $latestRun.FullName -Filter "BaoCao_Lab8_*.xlsx" | Select-Object -First 1
    $pdf  = Get-ChildItem -Path $latestRun.FullName -Filter "BaoCao_Lab8_*.pdf"  | Select-Object -First 1

    Write-Host "      Thu muc bao cao : $($latestRun.FullName)" -ForegroundColor Green
    if ($xlsx) { Write-Host "      Excel           : $($xlsx.FullName)" }
    if ($html) { Write-Host "      HTML            : $($html.FullName)" }
    if ($pdf)  { Write-Host "      PDF             : $($pdf.FullName)" }
    Write-Host "      TRX             : $(Join-Path $latestRun.FullName $trxName)"
    Write-Host "      ZIP             : $zipPath"

    if (-not $NoOpen -and $html) {
        Write-Host "[5/5] Mo bao cao HTML..." -ForegroundColor Cyan
        Start-Process $html.FullName
    }
}

exit $testExit
