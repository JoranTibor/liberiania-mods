# Eco Server Watchdog - stops the server cleanly (Ctrl+C, world is saved) WITHOUT the watchdog starting it again.
# Use it for maintenance. Start again with test-watchdog.ps1 (or create TEST-START.txt and wait max. 5 minutes).
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
$p = Get-Process -Name 'EcoServer' -ErrorAction SilentlyContinue | Select-Object -First 1
if (-not $p) { Write-Host 'The server is not running.'; exit 0 }
$h = Start-Process powershell.exe -ArgumentList @('-NoProfile','-ExecutionPolicy','Bypass','-File',"`"$(Join-Path $Here 'send-ctrl-c.ps1')`"",'-ProcessId',$p.Id) -WindowStyle Hidden -Wait -PassThru
if ($h.ExitCode -ne 0) { Write-Host "Ctrl+C failed (code $($h.ExitCode)). Use /manage maintenance in game instead." -ForegroundColor Red; exit 1 }
Write-Host 'Ctrl+C sent, waiting until the world is saved...'
$p.WaitForExit(600000) | Out-Null
if ($p.HasExited) { Write-Host 'Server stopped cleanly. The watchdog leaves it off.' -ForegroundColor Green } else { Write-Host 'Still running after 10 minutes - check the server.' -ForegroundColor Yellow }
