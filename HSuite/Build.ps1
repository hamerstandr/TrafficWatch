$ErrorActionPreference='Stop'
$targets = [ordered]@{
  Traffic='TrafficWatch/TrafficWatch.csproj'
  Center='HSuite/Center/H.Center.csproj'
  Player='companions/player/MusicPlayerH/MusicPlayerH.csproj'
  Downloads='companions/downloads/DownloadManagerH/DownloadManager/DownloadManager.csproj'
  Tasks='companions/tasks/ToDoHWork2/ToDoHWork2.csproj'
}
foreach ($repo in 'player','downloads','tasks') {
  foreach ($file in 'H.Core/Bus.cs','H.UI/Glass.cs','H.Core/H.Core.csproj','H.UI/H.UI.csproj') {
    $expected=(Get-Content "HSuite/$file" -Raw).Replace("`r","")
    $actual=(Get-Content "companions/$repo/HSuite/$file" -Raw).Replace("`r","")
    if ($expected -cne $actual) { throw "Different shared library in $repo ($file)" }
  }
}
foreach ($entry in $targets.GetEnumerator()) {
  dotnet publish $entry.Value -c Release -r win-x64 --self-contained true -o "bundle/$($entry.Key)" -p:DebugType=None
  if ($LASTEXITCODE) {throw "Publish failed for $($entry.Key)"}
}
Set-Content bundle/build.txt $env:GITHUB_RUN_ID
$compiler = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if (!(Test-Path $compiler)) { choco install innosetup -y --no-progress }
& $compiler "/DBuild=$env:GITHUB_RUN_NUMBER" HSuite/Setup.iss
if ($LASTEXITCODE) {throw 'Inno Setup failed'}
$p=Start-Process .\installer\H-Suite-Setup.exe -ArgumentList '/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART' -Wait -PassThru
if ($p.ExitCode) {throw "Install failed: $($p.ExitCode)"}
$dir="$env:LOCALAPPDATA\Programs\H Suite"
foreach ($path in 'Center\H.Center.exe','Traffic\TrafficWatch.exe','Player\MusicPlayerH.exe','Downloads\DownloadManagerH.exe','Tasks\ToDoHWork2.exe','Player\mobile.html') {
 if (!(Test-Path "$dir\$path")) {throw "Missing $path"}
}
Get-FileHash installer/H-Suite-Setup.exe | Format-List

foreach($entry in 'home','focus','notes') {
  $app=Start-Process "$dir\Center\H.Center.exe" -ArgumentList $entry -PassThru
  try {
    if (!$app.WaitForInputIdle(15000)) {throw "Startup timeout: $entry"}
    Start-Sleep -Seconds 1
    $app.Refresh()
    if ($app.HasExited -or !$app.MainWindowHandle.ToInt64()) { throw "No window for $entry" }
    Write-Output "Window opened: $($app.MainWindowTitle)"
  } finally { if(!$app.HasExited){$app.CloseMainWindow() | Out-Null} }
}
