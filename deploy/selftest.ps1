# Stardew Thaumaturge - in-game play-test with one command. Windows PowerShell 5.1.
# Builds the mod, puts it alone in a separate Mods folder (your normal Mods folder is not touched),
# starts Stardew through SMAPI, loads your most recent save, runs every play-test scenario,
# writes a report and screenshots, and quits WITHOUT saving.
#
#   deploy\selftest.bat                 (or)  deploy\selftest.ps1 -GamePath "D:\...\Stardew Valley"
param(
  [string]$GamePath = "",
  [int]$TimeoutMinutes = 10,
  [string]$Only = "",         # comma-separated scenarios; "journey" plays the hand checklist (sleeps, saves a temporary farm, reloads, deletes it)
  [switch]$Showcase,          # build the golem showcase bays and leave the game open to look around
  [switch]$AltarShowcase      # set up an Imbuing Altar ritual room and leave the game open to play rituals
)
$ErrorActionPreference = "Continue"
$root = Split-Path $PSScriptRoot -Parent
$work = Join-Path $env:LOCALAPPDATA "StardewThaumaturge\selftest"
$mods = Join-Path $work "Mods"
$zips = Join-Path $work "zip"
$out  = Join-Path $work "results"

function Stop-With([int]$code, [string]$text) {
  if ($code -eq 0) { Write-Host $text -ForegroundColor Green } else { Write-Host $text -ForegroundColor Red }
  exit $code
}

if (-not $GamePath) {
  $packSettings = Join-Path $env:LOCALAPPDATA "StardewModMaster\settings.json"
  if (Test-Path $packSettings) { $GamePath = (Get-Content $packSettings -Raw | ConvertFrom-Json).GamePath }
}
if (-not $GamePath) { $GamePath = "C:\Program Files (x86)\Steam\steamapps\common\Stardew Valley" }
$smapi = Join-Path $GamePath "StardewModdingAPI.exe"
if (-not (Test-Path $smapi)) { Stop-With 2 "SMAPI not found at $smapi. Pass -GamePath." }
if (Get-Process -Name "StardewModdingAPI", "Stardew Valley" -ErrorAction SilentlyContinue) {
  Stop-With 2 "Stardew Valley is already running. Close it and run the play-test again."
}

foreach ($d in @($mods, $zips, $out)) {
  if (Test-Path $d) { Remove-Item $d -Recurse -Force }
  New-Item -ItemType Directory -Force -Path $d | Out-Null
}

Write-Host "Building Stardew Thaumaturge ..."
$buildLog = Join-Path $work "build.log"
& dotnet build (Join-Path $root "src\StardewThaumaturge\StardewThaumaturge.csproj") -c Release `
    "-p:EnableModDeploy=false" "-p:ModZipPath=$zips" "-p:GamePath=$GamePath" *> $buildLog
if ($LASTEXITCODE -ne 0) { Get-Content $buildLog -Tail 30; Stop-With 2 "Build failed; log: $buildLog" }
$zip = Get-ChildItem $zips -Filter *.zip | Select-Object -First 1
if (-not $zip) { Stop-With 2 "The build made no mod zip." }
Expand-Archive -Path $zip.FullName -DestinationPath $mods -Force

$env:THAUM_SELFTEST = "1"
$env:THAUM_SELFTEST_DIR = $out
if ($Showcase) { $Only = "showcase" }
if ($AltarShowcase) { $Only = "altar-showcase"; $Showcase = $true }
if ($Only) { $env:THAUM_SELFTEST_ONLY = $Only }
Write-Host "Starting Stardew Valley for the play-test. It loads your latest save (never saved) and closes by itself."
$proc = Start-Process -FilePath $smapi -ArgumentList @("--mods-path", "`"$mods`"") -WorkingDirectory $GamePath -PassThru
if ($Showcase) {
  Remove-Item Env:THAUM_SELFTEST, Env:THAUM_SELFTEST_DIR, Env:THAUM_SELFTEST_ONLY -ErrorAction SilentlyContinue
  Stop-With 0 "The golem showcase is starting. It stays open; close the game when you're done. Your save is never written."
}
if (-not $proc.WaitForExit($TimeoutMinutes * 60 * 1000)) {
  Write-Host "Timed out after $TimeoutMinutes minutes; closing the game."
  Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
}
Remove-Item Env:THAUM_SELFTEST, Env:THAUM_SELFTEST_DIR, Env:THAUM_SELFTEST_ONLY -ErrorAction SilentlyContinue

$log = Join-Path $env:APPDATA "StardewValley\ErrorLogs\SMAPI-latest.txt"
if (Test-Path $log) {
  Copy-Item $log (Join-Path $out "SMAPI-latest.txt") -Force
  $errors = Select-String -Path $log -Pattern '\sERROR\s' | Select-Object -First 15
  if ($errors) {
    Write-Host "SMAPI logged errors:" -ForegroundColor Yellow
    $errors | ForEach-Object { Write-Host "  $($_.Line)" }
  }
}
$report = Join-Path $out "report.txt"
if (-not (Test-Path $report)) { Stop-With 2 "No report: the game closed before the play-test finished. See $out\SMAPI-latest.txt" }
$text = Get-Content $report -Raw
Write-Host $text
Write-Host "Report and screenshots: $out"
if ($text -like "THAUM-SELFTEST RESULT: PASS*") { Stop-With 0 "Play-test passed." }
Stop-With 1 "Play-test failed."
