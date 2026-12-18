# Eco Server Watchdog 1.3.1 (Windows) - keeps a dedicated Eco server running.
# Made by JoranTibor for the Eco server Liberiania [Sv Liber]. Free to use and change (MIT).
# Read README.md first. Windows Task Scheduler runs this script every 5 minutes (install-watchdog.ps1).
#
# The watchdog STARTS the server only when it is not running AND one of these is true:
#   A. Windows has just started (power cut, Windows Update reboot).
#   B. The server crashed: the newest Logs\log_*.log does not end with "Shutdown finished" (Eco 0.14.3 and later),
#      or Eco left Storage\<world>-log.db behind (Eco 0.14.2 and earlier; a clean stop removes it).
#   C. Daily restart: Configs\Maintenance.eco AutoShutdownHour is 0-23 and the world was saved around that hour.
#   R. RESTART-REQUEST.txt is in this folder: warn players (optional Discord), stop the server cleanly, start again.
#   T. TEST-START.txt is in this folder (start once, used by test-watchdog.ps1).
# It does NOT start the server when you stopped it yourself (Ctrl+C, /manage maintenance), or when
# PAUSE.txt, CRASHLOOP.txt or TOKEN-ERROR.txt is in this folder.
# It never kills the server: a restart is always a clean Ctrl+C stop (world saved). If that fails it only reports.
# NEW in 1.1.0: after every complete start it keeps a copy of your Mods\UserCode .cs files (last-good\). When a start
# fails within 2 minutes (no network or token problem), it puts changed .cs files back to that copy, sets new ones
# aside (copy in rollback-<date>\) and starts again. At most once per 6 hours. CRASHLOOP-FIXED.txt clears a crash loop.
# NEW in 1.2.0: crash detection for Eco 0.14.3. Statistics moved to SQLite there, so <world>-log.db no longer exists and
# 1.1.0 never saw a crash. Now the newest server log is checked for "Shutdown finished" (every clean stop writes it).
# NEW in 1.3.0: (1) mod-queue\ - put mod files that can only be replaced while the server is stopped (DLL mods) in
# mod-queue\ with the same folders as under Mods\ (mod-queue\SomeMod\SomeMod.dll -> Mods\SomeMod\SomeMod.dll); they are
# moved into place at the next start (also the daily restart). mod-queue\REMOVE.txt: one path per line, relative to Mods\,
# of files to take away. Old versions go to backup-mods-<date>\ in this folder. Never Mods\__core__.
# (2) optional process priority and minimum working set for EcoServer (off by default; see the settings). Useful when the
# server PC is also used for other things and Windows trims the server's memory (short hiccups when the world is saved).

# ============================== SETTINGS (change these) ==============================
$ServerDir         = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)  # folder with EcoServer.exe (default: parent of this folder)
$WebPort           = 3001        # Eco web server port (Network.eco WebServerPort); used to count online players
$BootWindowMinutes = 30          # "Windows has just started" window
$CheckSeconds      = 120         # after a start: still running after this many seconds = OK
$MaxRestartsPerDay = 2           # automatic restarts (RESTART-REQUEST / IP change) per day
$WarnMinutesEmpty  = 5           # wait after the warning when nobody is online
$WarnMinutesPlayers = 10         # wait after the warning when players are online
$CheckPublicIp     = $false      # $true: every 30 min compare your public IP with Network.eco (for home servers without a fixed IP)
$IpFilesToUpdate   = @('Configs\Network.eco')   # files where the old IP is replaced by the new one (add e.g. 'Configs\DiscordLink.eco')
$NetHost           = 'play.eco'  # DNS name that must resolve before a start (network ready?)
$RollbackModCode   = $true       # $true: a failed start puts changed Mods\UserCode .cs files back to the last version that started
$RollbackHours     = 6           # at most one automatic rollback per this many hours
$EcoPriority       = ''          # 1.3.0: '' = leave as is; 'AboveNormal' = give the server a bit more CPU priority than other programs
$EcoMinWorkingSetMB = 0          # 1.3.0: 0 = off; e.g. 4096 = ask Windows to keep at least 4 GB of the server in memory (soft limit)
# Optional Discord messages: put a Discord webhook URL (one line) in discord-webhook.txt in this folder.
# Leave the file away to disable. Keep it private: anyone with the URL can post in that channel.
$MsgRestartWarning = 'Maintenance: short server restart {0}. Reason: {1}. Back in about 10 minutes.'
$MsgBack           = 'The server is back online.'
$MsgRollback       = 'The server did not start ({0}). Changed mod code was put back to the last version that worked: {1} file(s) restored, {2} new file(s) set aside. Starting again.'
# =====================================================================================

$ErrorActionPreference = 'Stop'
$Here        = Split-Path -Parent $MyInvocation.MyCommand.Path
$ServerExe   = Join-Path $ServerDir 'EcoServer.exe'
$StorageDir  = Join-Path $ServerDir 'Storage'
$LogsDir     = Join-Path $ServerDir 'Logs'
$MaintConfig = Join-Path $ServerDir 'Configs\Maintenance.eco'
$NetConfig   = Join-Path $ServerDir 'Configs\Network.eco'
$LogFile     = Join-Path $Here 'watchdog.log'
$StartsLog   = Join-Path $Here 'starts.txt'
$StateFile   = Join-Path $Here 'last-status.txt'
$PauseFile   = Join-Path $Here 'PAUSE.txt'
$LoopFile    = Join-Path $Here 'CRASHLOOP.txt'
$AuthFile    = Join-Path $Here 'TOKEN-ERROR.txt'
$TokenFile   = Join-Path $Here 'server-token.txt'
$TestFile    = Join-Path $Here 'TEST-START.txt'
$RestartFile = Join-Path $Here 'RESTART-REQUEST.txt'
$RestartFail = Join-Path $Here 'RESTART-FAILED.txt'
$WarnedFile  = Join-Path $Here 'restart-warned.txt'
$RestartLog  = Join-Path $Here 'restarts.txt'
$IpCheckFile = Join-Path $Here 'last-ipcheck.txt'
$WebhookFile = Join-Path $Here 'discord-webhook.txt'
$CtrlCScript = Join-Path $Here 'send-ctrl-c.ps1'
$FixedFile   = Join-Path $Here 'CRASHLOOP-FIXED.txt'
$RollbackLog = Join-Path $Here 'ROLLED-BACK.txt'
$RollbackGo  = Join-Path $Here 'ROLLED-BACK-START.txt'
$UserCodeDir = Join-Path $ServerDir 'Mods\UserCode'
$GoodRoot    = Join-Path $Here 'last-good'
$GoodDir     = Join-Path $GoodRoot 'UserCode'
$GoodMarker  = Join-Path $GoodRoot 'source.txt'
$ModQueue    = Join-Path $Here 'mod-queue'
$ResFile     = Join-Path $Here 'last-resources.txt'

function Write-Log($msg) {
    Add-Content -Path $LogFile -Value ('{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $msg)
    $all = Get-Content $LogFile
    if ($all.Count -gt 2000) { $all | Select-Object -Last 2000 | Set-Content $LogFile }
}
# Log a status only when it changes (otherwise 288 identical lines per day).
function Write-State($msg) {
    $old = ''; if (Test-Path $StateFile) { $old = (Get-Content $StateFile -Raw).Trim() }
    if ($old -ne $msg) { Set-Content $StateFile $msg; Write-Log $msg }
}
function Write-Event($msg) { Set-Content $StateFile $msg; Write-Log $msg }

function Test-Network { try { $null = [System.Net.Dns]::GetHostAddresses($NetHost); $true } catch { $false } }

function Send-Discord($text) {
    if (-not (Test-Path $WebhookFile)) { return }
    try {
        $url = (Get-Content $WebhookFile -Raw).Trim()
        if ($url -notmatch '^https://(discord|discordapp)\.com/api/webhooks/') { Write-Log 'discord-webhook.txt does not contain a Discord webhook URL.'; return }
        $body = @{ content = $text; allowed_mentions = @{ parse = @() } } | ConvertTo-Json -Depth 4
        Invoke-RestMethod -Uri $url -Method Post -ContentType 'application/json; charset=utf-8' -Body ([Text.Encoding]::UTF8.GetBytes($body)) -TimeoutSec 15 | Out-Null
    } catch { Write-Log ('Discord message failed: ' + $_.Exception.Message) }
}

# Online players from the server's own web API (http://localhost:<WebPort>/info). -1 = unknown.
function Get-OnlineCount {
    try { return [int]((Invoke-RestMethod -Uri "http://localhost:$WebPort/info" -TimeoutSec 10).OnlinePlayers) } catch { return -1 }
}

function Get-ConfigIp {
    if (-not (Test-Path $NetConfig)) { return $null }
    $m = [regex]::Match([IO.File]::ReadAllText($NetConfig), '"RemoteAddress"\s*:\s*"(\d{1,3}(?:\.\d{1,3}){3})')
    if ($m.Success) { $m.Groups[1].Value } else { $null }
}
function Get-PublicIp {
    try {
        $a = ([string](Invoke-RestMethod -Uri 'https://api.ipify.org' -TimeoutSec 15)).Trim()
        $b = ([string](Invoke-RestMethod -Uri 'https://icanhazip.com' -TimeoutSec 15)).Trim()
    } catch { return $null }
    if ($a -match '^\d{1,3}(\.\d{1,3}){3}$' -and $a -eq $b) { $a } else { $null }
}
# Replace the old IP in the configured files. Makes a backup first and keeps the file encoding (BOM or not).
function Set-ConfigIp($old, $new) {
    $bdir = Join-Path $Here ('backup-ip-{0:yyyy-MM-dd-HHmm}' -f (Get-Date))
    New-Item -ItemType Directory -Path $bdir -Force | Out-Null
    foreach ($rel in $IpFilesToUpdate) {
        $f = Join-Path $ServerDir $rel
        if (-not (Test-Path $f)) { continue }
        Copy-Item $f (Join-Path $bdir (Split-Path $f -Leaf)) -Force
        $bytes = [IO.File]::ReadAllBytes($f)
        $bom = ($bytes.Length -ge 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF)
        $t = [IO.File]::ReadAllText($f)
        if ($t.Contains($old)) { [IO.File]::WriteAllText($f, $t.Replace($old, $new), (New-Object Text.UTF8Encoding($bom))) }
    }
    $bdir
}
function Test-IpChange($serverRunning) {
    if (-not $CheckPublicIp) { return }
    if ((Test-Path $IpCheckFile) -and ((Get-Date) - (Get-Item $IpCheckFile).LastWriteTime).TotalMinutes -lt 30) { return }
    $cfg = Get-ConfigIp; $pub = Get-PublicIp
    Set-Content $IpCheckFile ('{0:yyyy-MM-dd HH:mm:ss} config={1} public={2}' -f (Get-Date), $cfg, $pub)
    if (-not $cfg -or -not $pub -or $cfg -eq $pub) { return }
    $bdir = Set-ConfigIp $cfg $pub
    Write-Log "PUBLIC IP CHANGED: $cfg -> $pub. Config files updated (backup in $(Split-Path $bdir -Leaf)). Restart requested."
    if ($serverRunning -and -not (Test-Path $RestartFile)) { Set-Content $RestartFile "new server address (IP changed)" }
}

# Clean stop with Ctrl+C (world is saved). $true when the process ended within 10 minutes.
function Stop-EcoGracefully($proc) {
    if (-not (Test-Path $CtrlCScript)) { Write-Log 'RESTART: send-ctrl-c.ps1 is missing.'; return $false }
    $h = Start-Process -FilePath 'powershell.exe' -ArgumentList @('-NoProfile','-NonInteractive','-ExecutionPolicy','Bypass','-File',"`"$CtrlCScript`"",'-ProcessId',$proc.Id) -WindowStyle Hidden -Wait -PassThru
    if ($h.ExitCode -ne 0) { Write-Log "RESTART: Ctrl+C to pid $($proc.Id) failed (code $($h.ExitCode))."; return $false }
    $waited = 0
    while (-not $proc.HasExited -and $waited -lt 600) { Start-Sleep -Seconds 10; $waited += 10; $proc.Refresh() }
    $proc.HasExited
}

# TOKEN-ERROR.txt removes itself when a later start did log in with the token (it was not a token problem).
function Clear-StaleTokenError {
    if (-not (Test-Path $AuthFile)) { return }
    $since = (Get-Item $AuthFile).LastWriteTime
    $ok = Get-ChildItem -Path $LogsDir -Filter 'log_*.log' -File -ErrorAction SilentlyContinue |
          Where-Object { $_.LastWriteTime -gt $since } | Sort-Object LastWriteTime -Descending | Select-Object -First 5 |
          Where-Object { Select-String -Path $_.FullName -Pattern 'Logged in to Strange Cloud using user token' -SimpleMatch -Quiet } | Select-Object -First 1
    if ($ok) { Remove-Item $AuthFile -Force; Write-Log "TOKEN-ERROR.txt removed: the token worked later ($($ok.Name))." }
}

function Get-NewestEcoLog {
    Get-ChildItem -Path $LogsDir -Filter 'log_*.log' -File -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
}
function Get-RelPath($root, $full) { $full.Substring($root.TrimEnd('\').Length + 1) }

# 1.3.0: priority and minimum working set, once per server process (pid in last-resources.txt).
function Set-EcoResources($proc) {
    if (-not $EcoPriority -and $EcoMinWorkingSetMB -le 0) { return }
    $prev = ''; if (Test-Path $ResFile) { $prev = (Get-Content $ResFile -Raw -ErrorAction SilentlyContinue) }
    if ($prev -and $prev.Trim() -eq [string]$proc.Id) { return }
    Set-Content $ResFile ([string]$proc.Id)
    $done = @()
    if ($EcoPriority) {
        try { $proc.PriorityClass = [System.Diagnostics.ProcessPriorityClass]$EcoPriority; $done += "priority $EcoPriority" }
        catch { $done += ('priority failed: ' + $_.Exception.Message) }
    }
    if ($EcoMinWorkingSetMB -gt 0) {
        try {
            $min = [int64]$EcoMinWorkingSetMB * 1MB
            if ([int64]$proc.MaxWorkingSet -lt ($min * 2)) { $proc.MaxWorkingSet = [IntPtr]($min * 6) }
            $proc.MinWorkingSet = [IntPtr]$min
            $done += "minimum working set $EcoMinWorkingSetMB MB"
        } catch { $done += ('working set failed: ' + $_.Exception.Message) }
    }
    if ($done.Count -gt 0) { Write-Log ("RESOURCES (pid $($proc.Id)): " + ($done -join '; ')) }
}

# 1.3.0: mod-queue\ -> Mods\ at the next start (files only; never Mods\__core__).
function Invoke-ModQueue {
    if (-not (Test-Path $ModQueue)) { return }
    $modsRoot = Join-Path $ServerDir 'Mods'
    $okExt = @('.dll', '.cs', '.json', '.unity3d', '.pdb', '.txt', '.md')
    $delFile = Join-Path $ModQueue 'REMOVE.txt'
    $files = @(Get-ChildItem -Path $ModQueue -File -Recurse -ErrorAction SilentlyContinue | Where-Object { $_.FullName -ne $delFile })
    if ($files.Count -eq 0 -and -not (Test-Path $delFile)) { return }
    $bdir = Join-Path $Here ('backup-mods-{0:yyyy-MM-dd-HHmm}' -f (Get-Date))
    foreach ($f in $files) {
        $rel = Get-RelPath $ModQueue $f.FullName
        if ($rel -like '__core__*' -or $rel -match '\.\.' -or $okExt -notcontains $f.Extension.ToLower()) { Write-Log "MODS: $rel SKIPPED (not allowed)"; continue }
        $dest = Join-Path $modsRoot $rel
        try {
            if (Test-Path $dest) { $b = Join-Path $bdir $rel; New-Item -ItemType Directory -Path (Split-Path $b) -Force | Out-Null; Copy-Item $dest $b -Force; $what = 'replaced' } else { $what = 'new' }
            New-Item -ItemType Directory -Path (Split-Path $dest) -Force | Out-Null
            Move-Item $f.FullName $dest -Force
            Write-Log "MODS: $rel $what"
        } catch { Write-Log ("MODS: $rel FAILED: " + $_.Exception.Message) }
    }
    if (Test-Path $delFile) {
        foreach ($line in @(Get-Content $delFile)) {
            $rel = $line.Trim()
            if (-not $rel -or $rel.StartsWith('#')) { continue }
            if ($rel -like '__core__*' -or $rel -match '\.\.|[\*\?]' -or [System.IO.Path]::IsPathRooted($rel)) { Write-Log "MODS: remove $rel SKIPPED (not allowed)"; continue }
            $p = Join-Path $modsRoot $rel
            if (-not (Test-Path $p -PathType Leaf)) { Write-Log "MODS: remove $rel - not found"; continue }
            try { $b = Join-Path $bdir $rel; New-Item -ItemType Directory -Path (Split-Path $b) -Force | Out-Null; Move-Item $p $b -Force; Write-Log "MODS: $rel removed (moved to backup)" }
            catch { Write-Log ("MODS: remove $rel FAILED: " + $_.Exception.Message) }
        }
        Move-Item $delFile (Join-Path $Here ('REMOVE-done-{0:yyyy-MM-dd-HHmm}.txt' -f (Get-Date))) -Force
    }
    Get-ChildItem -Path $ModQueue -Directory -Recurse -ErrorAction SilentlyContinue | Sort-Object { $_.FullName.Length } -Descending |
        Where-Object { -not (Get-ChildItem -Path $_.FullName -Force -ErrorAction SilentlyContinue) } | ForEach-Object { Remove-Item $_.FullName -Force -ErrorAction SilentlyContinue }
    if (Test-Path $bdir) { Write-Log "MODS: old versions in $(Split-Path $bdir -Leaf)" }
}

# After a complete start ("Server Initialization ... Finished in"): keep the Mods\UserCode .cs files as last-good (once per log).
function Save-GoodCode {
    if (-not $RollbackModCode -or -not (Test-Path $UserCodeDir)) { return }
    $log = Get-NewestEcoLog
    if (-not $log) { return }
    if ((Test-Path $GoodMarker) -and ((Get-Content $GoodMarker -Raw).Trim() -eq $log.Name)) { return }
    if (-not (Select-String -Path $log.FullName -Pattern 'Server Initialization\s+\.\.\. Finished in' -Quiet)) { return }
    if (Select-String -Path $log.FullName -Pattern 'Failed to start the server' -SimpleMatch -Quiet) { return }
    New-Item -ItemType Directory -Path $GoodRoot -Force | Out-Null
    $tmp = Join-Path $GoodRoot 'UserCode.new'
    if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
    New-Item -ItemType Directory -Path $tmp -Force | Out-Null
    $n = 0
    foreach ($f in (Get-ChildItem -Path $UserCodeDir -Filter '*.cs' -File -Recurse -ErrorAction SilentlyContinue)) {
        $dst = Join-Path $tmp (Get-RelPath $UserCodeDir $f.FullName)
        New-Item -ItemType Directory -Path (Split-Path $dst -Parent) -Force | Out-Null
        Copy-Item -LiteralPath $f.FullName -Destination $dst -Force; $n++
    }
    if (Test-Path $GoodDir) { Remove-Item $GoodDir -Recurse -Force }
    Rename-Item $tmp 'UserCode'
    Set-Content $GoodMarker $log.Name
    Write-Log "Last-good mod code saved: $n .cs files from Mods\UserCode (start $($log.Name) was complete)."
}

# After a failed start: put changed .cs files back to last-good and set new ones aside. Returns the number of files.
function Restore-GoodCode($logName) {
    if (-not $RollbackModCode) { return 0 }
    if (-not (Test-Path $GoodDir)) { Write-Log 'Rollback not possible: no last-good mod code yet.'; return 0 }
    if ((Test-Path $RollbackLog) -and ((Get-Date) - (Get-Item $RollbackLog).LastWriteTime).TotalHours -lt $RollbackHours) {
        Write-Log "Rollback skipped: already rolled back in the last $RollbackHours hours."; return 0
    }
    $bdir = Join-Path $Here ('rollback-{0:yyyy-MM-dd-HHmm}' -f (Get-Date))
    $changed = @(); $added = @()
    foreach ($f in (Get-ChildItem -Path $UserCodeDir -Filter '*.cs' -File -Recurse -ErrorAction SilentlyContinue)) {
        $rel = Get-RelPath $UserCodeDir $f.FullName
        $good = Join-Path $GoodDir $rel
        if (-not (Test-Path -LiteralPath $good)) { $added += $rel; continue }
        if ((Get-FileHash -LiteralPath $f.FullName -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $good -Algorithm SHA256).Hash) { $changed += $rel }
    }
    if (($changed.Count + $added.Count) -eq 0) { Write-Log 'Rollback: Mods\UserCode is the same as last-good, the cause is somewhere else.'; return 0 }
    foreach ($rel in ($changed + $added)) {
        $dst = Join-Path $bdir $rel
        New-Item -ItemType Directory -Path (Split-Path $dst -Parent) -Force | Out-Null
        Copy-Item -LiteralPath (Join-Path $UserCodeDir $rel) -Destination $dst -Force
    }
    foreach ($rel in $changed) { Copy-Item -LiteralPath (Join-Path $GoodDir $rel) -Destination (Join-Path $UserCodeDir $rel) -Force }
    foreach ($rel in $added)   { Remove-Item -LiteralPath (Join-Path $UserCodeDir $rel) -Force }
    $list = (@($changed | ForEach-Object { "restored: $_" }) + @($added | ForEach-Object { "set aside (new): $_" })) -join '; '
    Set-Content $RollbackLog ('{0:yyyy-MM-dd HH:mm:ss}  start failed ({1}); {2}' -f (Get-Date), $logName, $list)
    Write-Log "ROLLED BACK after a failed start ($logName): $list. Copy of what was removed: $bdir"
    Send-Discord ($MsgRollback -f $logName, $changed.Count, $added.Count)
    return ($changed.Count + $added.Count)
}

try {
    Clear-StaleTokenError
    if (Test-Path $PauseFile) { Write-State 'PAUSE.txt present - watchdog does nothing.'; exit 0 }
    $fixedStart = $false
    if (Test-Path $FixedFile) {
        $fixWhy = (Get-Content $FixedFile -Raw).Trim()
        Remove-Item $FixedFile -Force
        if (Test-Path $LoopFile) {
            Remove-Item $LoopFile -Force
            Remove-Item $StartsLog -Force -ErrorAction SilentlyContinue
            Write-Log "CRASHLOOP cleared with CRASHLOOP-FIXED.txt: $fixWhy"
            $fixedStart = $true
        }
    }
    if (Test-Path $LoopFile)  { Write-State 'CRASHLOOP.txt present - waiting for a human (see README).'; exit 0 }
    if (Test-Path $AuthFile)  { Write-State 'TOKEN-ERROR.txt present - make a new server token (see README).'; exit 0 }

    $running = Get-Process -Name 'EcoServer' -ErrorAction SilentlyContinue | Select-Object -First 1
    try { Test-IpChange ([bool]$running) } catch { Write-Log ('IP check failed: ' + $_.Exception.Message) }

    # --- Restart request ---
    $restartNow = $false
    if ((Test-Path $RestartFile) -and -not (Test-Path $RestartFail)) {
        $why = (Get-Content $RestartFile -Raw).Trim(); if (-not $why) { $why = 'maintenance' }
        # 1.3.1: a request that starts with MANUAL is one the owner asked for by hand. It does not count for the day limit.
        $manual = $why -match '^MANUAL\b'
        if ($manual) { $why = ($why -replace '^MANUAL[\s:,-]*', '').Trim(); if (-not $why) { $why = 'maintenance' } }
        $today = @(); if (Test-Path $RestartLog) { $today = @(Get-Content $RestartLog | Where-Object { $_ -like ((Get-Date).ToString('yyyy-MM-dd') + '*') }) }
        if ($today.Count -ge $MaxRestartsPerDay -and -not $manual) {
            Write-State "RESTART-REQUEST ignored: already $MaxRestartsPerDay automatic restarts today ($why)."
        } elseif (-not $running) {
            Remove-Item $RestartFile -Force; $restartNow = $true
            Write-Log "Restart request while the server is off: starting ($why)."
        } else {
            $players = Get-OnlineCount
            if (-not (Test-Path $WarnedFile)) {
                Set-Content $WarnedFile (Get-Date -Format 'yyyy-MM-dd HH:mm:ss')
                $when = if ($players -gt 0 -or $players -lt 0) { "in about $WarnMinutesPlayers minutes" } else { "in about $WarnMinutesEmpty minutes" }
                Send-Discord ($MsgRestartWarning -f $when, $why)
                Write-Log "Restart request: warning sent (online players: $players)."
            }
            $since = ((Get-Date) - (Get-Item $WarnedFile).LastWriteTime).TotalMinutes
            if (($players -eq 0 -and $since -ge $WarnMinutesEmpty) -or $since -ge $WarnMinutesPlayers) {
                Write-Log "RESTART: clean stop (pid $($running.Id); online players: $players; reason: $why)."
                if (Stop-EcoGracefully $running) {
                    Remove-Item $RestartFile, $WarnedFile -Force -ErrorAction SilentlyContinue
                    if ($manual) { Write-Log 'RESTART: manual request, not counted for the day limit.' }
                    else { Add-Content $RestartLog ('{0:yyyy-MM-dd HH:mm:ss}  {1}' -f (Get-Date), $why) }
                    $restartNow = $true; $running = $null
                } else {
                    Set-Content $RestartFail "Clean stop failed ($(Get-Date)). Reason of the request: $why. Stop the server yourself, then delete this file and RESTART-REQUEST.txt."
                    Write-Event 'RESTART FAILED: the server did not stop cleanly. See RESTART-FAILED.txt.'
                    exit 0
                }
            } else { Write-State "Restart planned ($why), waiting after the warning."; exit 0 }
        }
    }

    if ($running) {
        Write-State 'Server is running.'
        try { Set-EcoResources $running } catch { Write-Log ('RESOURCES: ' + $_.Exception.Message) }
        try { Save-GoodCode } catch { Write-Log ('Saving last-good mod code failed: ' + $_.Exception.Message) }
        exit 0
    }

    $now = Get-Date
    $reason = $null
    if ($restartNow) { $reason = 'restart request' }
    if (-not $reason -and $fixedStart) { $reason = 'crash loop fixed (CRASHLOOP-FIXED.txt)' }
    if (-not $reason -and (Test-Path $RollbackGo)) { Remove-Item $RollbackGo -Force; $reason = 'after rolling back to the last-good mod code' }
    if (-not $reason -and (Test-Path $TestFile)) { Remove-Item $TestFile -Force; $reason = 'test (TEST-START.txt)' }
    if (-not $reason) {
        $boot = (Get-CimInstance Win32_OperatingSystem).LastBootUpTime
        if (($now - $boot).TotalMinutes -lt $BootWindowMinutes) { $reason = 'Windows has just started' }
    }
    if (-not $reason) {
        $crashDb = Get-ChildItem -Path $StorageDir -Filter '*-log.db' -File -ErrorAction SilentlyContinue | Where-Object { $_.Name -ne 'Game-log.db' } | Select-Object -First 1
        if ($crashDb) { $reason = "server did not stop cleanly ($($crashDb.Name) is still there)" }
    }
    if (-not $reason) {
        # Eco 0.14.3+: no <world>-log.db any more. A clean stop (Ctrl+C, /manage maintenance, daily restart) always logs "Shutdown finished".
        $lastLog = Get-NewestEcoLog
        if ($lastLog -and -not (Select-String -LiteralPath $lastLog.FullName -SimpleMatch 'Shutdown finished' -Quiet -ErrorAction SilentlyContinue)) {
            $reason = "server did not stop cleanly ($($lastLog.Name) has no 'Shutdown finished')"
        }
    }
    if (-not $reason -and (Test-Path $MaintConfig)) {
        $hour = [int]((Get-Content $MaintConfig -Raw | ConvertFrom-Json).AutoShutdownHour)
        if ($hour -ge 0 -and $hour -le 23) {
            $slot = $now.Date.AddHours($hour); if ($now -lt $slot) { $slot = $slot.AddDays(-1) }
            $world = Get-ChildItem -Path $StorageDir -Filter '*.eco' -File | Where-Object { $_.Name -ne 'Game.eco' } | Sort-Object LastWriteTime -Descending | Select-Object -First 1
            if ($world -and ($now - $slot).TotalMinutes -lt 60 -and $world.LastWriteTime -ge $slot.AddMinutes(-5)) { $reason = "daily restart at $($hour):00" }
        }
    }
    if (-not $reason) { Write-State 'Server was stopped cleanly (by a person) - it stays off. Start it yourself when you are done.'; exit 0 }

    $token = ''; if (Test-Path $TokenFile) { $token = (Get-Content $TokenFile -Raw).Trim() }
    if (-not $token) { Write-State "NOT STARTED ($reason): server-token.txt is missing or empty. Run set-token.ps1 (see README)."; exit 0 }
    if ($token -match '[\s"]') { Write-State "NOT STARTED ($reason): server-token.txt contains spaces or quotes. Run set-token.ps1 again."; exit 0 }

    $recent = @()
    if (Test-Path $StartsLog) {
        $recent = @(Get-Content $StartsLog | Where-Object { $_ } | ForEach-Object { [datetime]::ParseExact($_, 'yyyy-MM-dd HH:mm:ss', $null) } | Where-Object { $_ -gt $now.AddMinutes(-30) })
    }
    if ($recent.Count -ge 3) {
        Set-Content $LoopFile "Watchdog stopped: 3 starts within 30 minutes ($now). Check Logs\ for the cause, fix it, then delete this file."
        Write-State 'CRASHLOOP: 3 starts within 30 minutes - no more starts until CRASHLOOP.txt is deleted.'
        exit 0
    }
    if (-not (Test-Network)) { Write-State "WAITING FOR NETWORK ($reason): $NetHost cannot be resolved - trying again in 5 minutes."; exit 0 }
    if (-not (Test-Path $ServerExe)) { Write-State "ERROR: $ServerExe not found (check `$ServerDir in the settings)."; exit 1 }

    try { Invoke-ModQueue } catch { Write-Log ('Mod queue failed: ' + $_.Exception.Message) }
    $proc = Start-Process -FilePath $ServerExe -WorkingDirectory $ServerDir -ArgumentList "-userToken=$token" -PassThru
    $null = $proc.Handle
    (@($recent | ForEach-Object { $_.ToString('yyyy-MM-dd HH:mm:ss') }) + $now.ToString('yyyy-MM-dd HH:mm:ss')) | Set-Content $StartsLog
    Write-Event "Start: $reason (pid $($proc.Id))"

    $waited = 0
    while (-not $proc.HasExited -and $waited -lt $CheckSeconds) { Start-Sleep -Seconds 5; $waited += 5 }
    if (-not $proc.HasExited) {
        Write-Event "Server started and still running after $CheckSeconds seconds: $reason"
        if ($reason -eq 'restart request') { Send-Discord $MsgBack }
        exit 0
    }

    $newest = Get-ChildItem -Path $LogsDir -Filter 'log_*.log' -File -ErrorAction SilentlyContinue | Sort-Object LastWriteTime -Descending | Select-Object -First 1
    $text = ''; if ($newest) { $text = Get-Content $newest.FullName -Raw -ErrorAction SilentlyContinue }
    $logName = if ($newest) { $newest.Name } else { '(no log found)' }
    if ($text -match 'No such host is known|name could not be resolved|connection attempt failed|actively refused|timed out|Network is unreachable|No connection could be made') {
        Write-Event "NETWORK ERROR while logging in to Strange Cloud (Logs\$logName) - not a token problem. Trying again next round."
    } elseif ($text -match 'Authentication to Strange Cloud failed|authentication with user token failed') {
        Set-Content $AuthFile "Watchdog stopped ($now): the server could not log in to Strange Cloud with the token in server-token.txt. See Logs\$logName. First check https://github.com/StrangeLoopGames/EcoServicesMonitor (Strange Cloud outage?). Otherwise make a new token on play.eco and run set-token.ps1 (that deletes this file)."
        Write-Event "TOKEN ERROR: login to Strange Cloud failed (Logs\$logName). No more starts until TOKEN-ERROR.txt is gone."
    } else {
        Write-Event "Server stopped within $CheckSeconds seconds after the start (exit code $($proc.ExitCode)). See Logs\$logName."
        # New or changed mod code is the most likely cause: back to last-good, start again next round.
        $n = 0
        try { $n = Restore-GoodCode $logName } catch { Write-Log ('Rollback failed: ' + $_.Exception.Message) }
        if ($n -gt 0) { Set-Content $RollbackGo (Get-Date -Format 'yyyy-MM-dd HH:mm:ss') }
    }
}
catch { Write-Log ('ERROR: ' + $_.Exception.Message); exit 1 }
