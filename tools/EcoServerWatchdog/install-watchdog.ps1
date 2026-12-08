# Eco Server Watchdog - installs the watchdog as a Windows scheduled task.
# RUN: right-click PowerShell -> "Run as administrator", then:
#   Set-ExecutionPolicy -Scope Process Bypass -Force
#   & "<your Eco Server folder>\EcoServerWatchdog\install-watchdog.ps1"
# The task runs as YOUR account with logon type S4U: Windows also starts it when nobody is logged in
# (after a reboot), and no password is stored. It runs at Windows start (after 1 minute) and every 5 minutes.
# Note: a server started by the watchdog has no visible window. Stop it with /manage maintenance in game,
# or with send-ctrl-c.ps1 (see README).
$ErrorActionPreference = 'Stop'
$TaskName = 'EcoServerWatchdog'
$Here     = Split-Path -Parent $MyInvocation.MyCommand.Path
$Script   = Join-Path $Here 'watchdog.ps1'
function Step($n, $t) { Write-Host "[$n] $t" -ForegroundColor Cyan }

Step 0 'Checking administrator rights'
$isAdmin = ([Security.Principal.WindowsPrincipal][Security.Principal.WindowsIdentity]::GetCurrent()).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
if (-not $isAdmin) { Write-Host 'STOP: start PowerShell with "Run as administrator".' -ForegroundColor Red; exit 1 }
if (-not (Test-Path $Script)) { Write-Host "STOP: $Script not found." -ForegroundColor Red; exit 1 }
if (-not (Test-Path (Join-Path (Split-Path -Parent $Here) 'EcoServer.exe'))) {
    Write-Host 'WARNING: EcoServer.exe is not in the parent folder. Put this folder inside your Eco Server folder, or set $ServerDir in watchdog.ps1.' -ForegroundColor Yellow
}
Step 1 'Existing tasks with "Eco" in the name (NOT changed):'
Get-ScheduledTask | Where-Object { $_.TaskName -like '*Eco*' -and $_.TaskName -ne $TaskName } | Format-Table TaskName, State, TaskPath -AutoSize
try {
    Step 2 'Creating the task'
    $action  = New-ScheduledTaskAction -Execute 'powershell.exe' -Argument "-NoProfile -NonInteractive -WindowStyle Hidden -ExecutionPolicy Bypass -File `"$Script`"" -WorkingDirectory $Here
    $tBoot   = New-ScheduledTaskTrigger -AtStartup; $tBoot.Delay = 'PT1M'
    $tRepeat = New-ScheduledTaskTrigger -Once -At (Get-Date).AddMinutes(1) -RepetitionInterval (New-TimeSpan -Minutes 5)
    $princ   = New-ScheduledTaskPrincipal -UserId "$env:USERDOMAIN\$env:USERNAME" -LogonType S4U -RunLevel Highest
    $set     = New-ScheduledTaskSettingsSet -MultipleInstances IgnoreNew -StartWhenAvailable -AllowStartIfOnBatteries -DontStopIfGoingOnBatteries -ExecutionTimeLimit ([TimeSpan]::Zero)
    Register-ScheduledTask -TaskName $TaskName -Action $action -Trigger @($tBoot, $tRepeat) -Principal $princ -Settings $set -Description 'Eco Server Watchdog: starts EcoServer.exe after a reboot, crash or daily restart.' -Force | Out-Null
    Get-ScheduledTask -TaskName $TaskName | Format-List TaskName, State
    Write-Host 'DONE. Next: set-token.ps1, then test-watchdog.ps1 (see README).' -ForegroundColor Green
} catch { Write-Host ('FAILED: ' + $_.Exception.Message) -ForegroundColor Red; exit 1 }
