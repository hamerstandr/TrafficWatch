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
New-Item -ItemType Directory -Force installer | Out-Null
$signTool=Get-ChildItem 'C:\Program Files (x86)\Windows Kits\10\bin\*\x64\signtool.exe' | Sort-Object FullName -Descending | Select-Object -First 1
if(!$signTool){throw 'Windows SDK signing tools required'}
if ($env:HSUITE_SIGNING_THUMBPRINT) {
 $thumb=$env:HSUITE_SIGNING_THUMBPRINT
 $cert=Get-Item "Cert:\CurrentUser\My\$thumb"
 Export-Certificate -Cert $cert -FilePath installer/H-Suite.cer | Out-Null
} else {
 $thumb=& ./HSuite/New-SigningFiles.ps1 -OutputDirectory (Join-Path $PWD 'installer') -Temporary
 $cert=Get-Item "Cert:\CurrentUser\My\$thumb"
}
function Set-SuiteSignature([string]$File){
 & $signTool.FullName sign /fd SHA256 /sha1 $thumb /s My $File
 if($LASTEXITCODE){throw "Sign failed: $File"}
}
foreach($entry in 'Center\H.Center.exe','Traffic\TrafficWatch.exe','Player\MusicPlayerH.exe','Downloads\DownloadManagerH.exe','Tasks\ToDoHWork2.exe'){
 Set-SuiteSignature "bundle\$entry"
}
Set-Content bundle/build.txt $env:GITHUB_RUN_ID
$compiler = "C:\Program Files (x86)\Inno Setup 6\ISCC.exe"
if (!(Test-Path $compiler)) { choco install innosetup -y --no-progress }
& $compiler "/DBuild=$env:GITHUB_RUN_NUMBER" HSuite/Setup.iss
if ($LASTEXITCODE) {throw 'Inno Setup failed'}
$setup=(Resolve-Path installer/H-Suite-Setup.exe).Path
Set-SuiteSignature $setup
$key=[System.Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPrivateKey($cert)
$stream=[System.IO.File]::OpenRead($setup)
try{
 $signature=$key.SignData($stream,[System.Security.Cryptography.HashAlgorithmName]::SHA256,[System.Security.Cryptography.RSASignaturePadding]::Pkcs1)
 [System.IO.File]::WriteAllBytes((Join-Path $PWD 'installer/H-Suite-Setup.sig'),$signature)
}finally{$stream.Dispose();$key.Dispose()}
if (!$env:HSUITE_SIGNING_THUMBPRINT) {Remove-Item "Cert:\CurrentUser\My\$thumb" -DeleteKey}
Copy-Item HSuite/Install-HSuite.ps1,HSuite/Test-Laptop.ps1 installer
$hash=(Get-FileHash $setup).Hash
Write-Output "INSTALLER_SHA256=$hash"
Set-Content installer/SHA256.txt $hash
& ./installer/Install-HSuite.ps1 -ExpectedSha256 $hash -TestWindows
$dir="$env:LOCALAPPDATA\Programs\H Suite"
foreach ($path in 'Center\H.Center.exe','Traffic\TrafficWatch.exe','Player\MusicPlayerH.exe','Downloads\DownloadManagerH.exe','Tasks\ToDoHWork2.exe','Player\mobile.html') {
 if (!(Test-Path "$dir\$path")) {throw "Missing $path"}
}
Get-FileHash installer/H-Suite-Setup.exe | Format-List

