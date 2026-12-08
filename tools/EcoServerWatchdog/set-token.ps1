# Eco Server Watchdog - saves your Strange Cloud server token for the watchdog.
# Why: the scheduled task runs without a logged-in user, so EcoServer cannot use your Steam login.
# Make a token: https://play.eco -> Login (top right) -> Server Authentication -> Generate Token -> copy.
# RUN: PowerShell "Run as administrator", then:
#   Set-ExecutionPolicy -Scope Process Bypass -Force
#   & "<your Eco Server folder>\EcoServerWatchdog\set-token.ps1"
# The token is not shown while pasting. It is saved in server-token.txt, readable only by your account,
# Administrators and SYSTEM. NEVER share that file or upload it anywhere.
$ErrorActionPreference = 'Stop'
$Here = Split-Path -Parent $MyInvocation.MyCommand.Path
$TokenFile = Join-Path $Here 'server-token.txt'
$sec  = Read-Host 'Paste the token (right-click or Ctrl+V; you will not see it) and press Enter' -AsSecureString
$bstr = [Runtime.InteropServices.Marshal]::SecureStringToBSTR($sec)
$token = ([Runtime.InteropServices.Marshal]::PtrToStringBSTR($bstr)).Trim()
[Runtime.InteropServices.Marshal]::ZeroFreeBSTR($bstr)
if ($token.Length -lt 10 -or $token -match '[\s"<>]') { Write-Host 'STOP: this does not look like a token. Nothing saved.' -ForegroundColor Red; exit 1 }
Set-Content -Path $TokenFile -Value $token -NoNewline -Encoding ASCII
$me = "$env:USERDOMAIN\$env:USERNAME"
& icacls $TokenFile /inheritance:r /grant:r "$($me):(R,W)" '*S-1-5-32-544:(F)' '*S-1-5-18:(F)' | Out-Null
foreach ($f in 'TOKEN-ERROR.txt','CRASHLOOP.txt') { $p = Join-Path $Here $f; if (Test-Path $p) { Remove-Item $p -Force; Write-Host "$f removed." } }
Write-Host "DONE: token saved ($($token.Length) characters, readable only for $me). Next: test-watchdog.ps1" -ForegroundColor Green
