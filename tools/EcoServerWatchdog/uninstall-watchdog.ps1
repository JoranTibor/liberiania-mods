# Removes only the scheduled task 'EcoServerWatchdog' (run as administrator). Does not touch the server.
Unregister-ScheduledTask -TaskName 'EcoServerWatchdog' -Confirm:$false
Write-Host 'Watchdog task removed.'
