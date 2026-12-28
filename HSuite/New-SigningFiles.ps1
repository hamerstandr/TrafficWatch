[CmdletBinding()]
param([string]$OutputDirectory = (Join-Path $env:LOCALAPPDATA 'HSuite\Signing'),[switch]$Temporary)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Force -Path $OutputDirectory | Out-Null
$public=Join-Path $OutputDirectory 'H-Suite.cer'
if (Test-Path $public) {throw 'Signing identity already exists. Reuse its thumbprint instead of overwriting.'}
$subject=if($Temporary){'CN=H Suite CI Test Only'}else{'CN=H Suite Local Development'}
$cert=New-SelfSignedCertificate -Subject $subject -Type CodeSigningCert -CertStoreLocation Cert:\CurrentUser\My -KeyAlgorithm RSA -KeyLength 3072 -HashAlgorithm SHA256 -KeyExportPolicy NonExportable -NotAfter (Get-Date).AddYears(1)
Export-Certificate -Cert $cert -FilePath $public | Out-Null
Set-Content (Join-Path $OutputDirectory 'thumbprint.txt') $cert.Thumbprint
$cert.Thumbprint
