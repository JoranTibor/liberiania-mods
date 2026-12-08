# Eco Server Watchdog - tests whether the watchdog can really start your server (no reboot needed).
# CONDITION: the server is OFF (stopped cleanly) and set-token.ps1 is done.
# RUN: PowerShell "Run as administrator", then:
#   Set-ExecutionPolicy -Scope Process Bypass -Force
#   & "<your Eco Server folder>\EcoServerWatchdog\test-watchdog.ps1"
$ErrorActionPreference = 'Stop'
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
if (Get-Process -Name 'EcoServer' -ErrorAction SilentlyContinue) { Write-Host 'STOP: the server is still running. Stop it cleanly first.' -ForegroundColor Red; exit 1 }
if (-not (Test-Path (Join-Path $Here 'server-token.txt'))) { Write-Host 'STOP: server-token.txt is missing. Run set-token.ps1 first.' -ForegroundColor Red; exit 1 }
foreach ($f in 'PAUSE.txt','CRASHLOOP.txt','TOKEN-ERROR.txt') { if (Test-Path (Join-Path $Here $f)) { Write-Host "STOP: $f is in this folder. Read it, fix the cause and delete it." -ForegroundColor Red; exit 1 } }
New-Item -Path (Join-Path $Here 'TEST-START.txt') -ItemType File -Force | Out-Null
Start-ScheduledTask -TaskName 'EcoServerWatchdog'
Write-Host 'Watchdog started. Waiting about 2.5 minutes...' -ForegroundColor Cyan
Start-Sleep -Seconds 150
Get-Content (Join-Path $Here 'watchdog.log') -Tail 4
if (Get-Process -Name 'EcoServer' -ErrorAction SilentlyContinue) { Write-Host 'SUCCESS: EcoServer is running (in the background).' -ForegroundColor Green }
else { Write-Host 'NOT OK: EcoServer is not running. Read watchdog.log and the newest file in Logs\.' -ForegroundColor Red }
