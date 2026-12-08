# Eco Server Watchdog helper: sends Ctrl+C to the console of EcoServer.exe, so Eco stops cleanly
# (saves the world and configs), exactly like pressing Ctrl+C in the server window.
# Started by watchdog.ps1 as a SEPARATE process, because it detaches from its own console.
param([Parameter(Mandatory=$true)][int]$ProcessId)
$code = @'
using System;
using System.Runtime.InteropServices;
public static class EcoCtrlC {
    [DllImport("kernel32.dll", SetLastError=true)] public static extern bool FreeConsole();
    [DllImport("kernel32.dll", SetLastError=true)] public static extern bool AttachConsole(uint pid);
    [DllImport("kernel32.dll", SetLastError=true)] public static extern bool SetConsoleCtrlHandler(IntPtr handler, bool add);
    [DllImport("kernel32.dll", SetLastError=true)] public static extern bool GenerateConsoleCtrlEvent(uint ctrlEvent, uint groupId);
}
'@
Add-Type -TypeDefinition $code
[void][EcoCtrlC]::FreeConsole()
if (-not [EcoCtrlC]::AttachConsole([uint32]$ProcessId)) { exit 2 }
[void][EcoCtrlC]::SetConsoleCtrlHandler([IntPtr]::Zero, $true)   # ignore it ourselves
$ok = [EcoCtrlC]::GenerateConsoleCtrlEvent(0, 0)                  # 0 = CTRL_C_EVENT
Start-Sleep -Seconds 2
[void][EcoCtrlC]::FreeConsole()
if ($ok) { exit 0 } else { exit 3 }
