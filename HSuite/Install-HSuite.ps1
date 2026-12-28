[CmdletBinding()]
param([Parameter(Mandatory)][ValidatePattern('^[0-9a-fA-F]{64}$')][string]$ExpectedSha256,[switch]$TestWindows)
$ErrorActionPreference='Stop'
$setup=Join-Path $PSScriptRoot 'H-Suite-Setup.exe'
$hash=(Get-FileHash -LiteralPath $setup -Algorithm SHA256).Hash
if($hash -ne $ExpectedSha256){throw 'Installer hash mismatch'}
$cert=New-Object System.Security.Cryptography.X509Certificates.X509Certificate2 (Join-Path $PSScriptRoot 'H-Suite.cer')
$signer=[System.Security.Cryptography.X509Certificates.X509Certificate]::CreateFromSignedFile($setup)
if($signer.GetCertHashString() -ne $cert.Thumbprint){throw 'Unexpected Authenticode signer'}
$stream=[System.IO.File]::OpenRead($setup)
$key=[System.Security.Cryptography.X509Certificates.RSACertificateExtensions]::GetRSAPublicKey($cert)
try{
 $sig=[System.IO.File]::ReadAllBytes((Join-Path $PSScriptRoot 'H-Suite-Setup.sig'))
 if(!$key.VerifyData($stream,$sig,[System.Security.Cryptography.HashAlgorithmName]::SHA256,[System.Security.Cryptography.RSASignaturePadding]::Pkcs1)){throw 'Invalid installer signature'}
} finally {$stream.Dispose();$key.Dispose()}
$p=Start-Process -FilePath $setup -ArgumentList '/VERYSILENT','/SUPPRESSMSGBOXES','/NORESTART','/NOCLOSEAPPLICATIONS' -Wait -PassThru
if($p.ExitCode){throw "Setup failed $($p.ExitCode)"}
if ($TestWindows) { & (Join-Path $PSScriptRoot 'Test-Laptop.ps1') }
