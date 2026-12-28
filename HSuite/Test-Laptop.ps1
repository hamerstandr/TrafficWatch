[CmdletBinding()]
param([string]$InstallDirectory="$env:LOCALAPPDATA\Programs\H Suite")
$ErrorActionPreference='Stop'
$report=Join-Path $env:TEMP ('HSuite-Test-'+(Get-Date -Format yyyyMMddHHmmss)+'.txt')
foreach($entry in 'home','focus','notes','storage','drop','clipboard','gallery','remote'){
 $app=Start-Process -FilePath "$InstallDirectory\Center\H.Center.exe" -ArgumentList $entry -PassThru
 try {
    if (!$app.WaitForInputIdle(20000)) {throw "Startup timeout: $entry"}
    Start-Sleep -Seconds 1
    $app.Refresh()
    if ($app.HasExited -or !$app.MainWindowHandle.ToInt64()) { throw "No window for $entry" }
    "Window opened: $($app.MainWindowTitle)" | Tee-Object -FilePath $report -Append
 } finally { if(!$app.HasExited){$app.CloseMainWindow() | Out-Null} }
}
"Report: $report"
