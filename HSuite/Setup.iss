[Setup]
AppId=hamerstandr.HSuite
AppName=H Suite
AppVersion=1.1.{#Build}
DefaultDirName={localappdata}\Programs\H Suite
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\installer
OutputBaseFilename=H-Suite-Setup
Compression=lzma2/fast
SolidCompression=yes
UninstallDisplayIcon={app}\Center\H.Center.exe
CloseApplications=yes
[Files]
Source: "..\bundle\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{userprograms}\H Suite\H Suite"; Filename: "{app}\Center\H.Center.exe"
Name: "{userprograms}\H Suite\H.Focus"; Filename: "{app}\Center\H.Center.exe"; Parameters: "focus"
Name: "{userprograms}\H Suite\H.Notes"; Filename: "{app}\Center\H.Center.exe"; Parameters: "notes"
Name: "{userprograms}\H Suite\TrafficWatch"; Filename: "{app}\Traffic\TrafficWatch.exe"; WorkingDir: "{app}\Traffic"
Name: "{userprograms}\H Suite\Music Player H"; Filename: "{app}\Player\MusicPlayerH.exe"; WorkingDir: "{app}\Player"
Name: "{userprograms}\H Suite\DownloadManagerH"; Filename: "{app}\Downloads\DownloadManagerH.exe"; WorkingDir: "{app}\Downloads"
Name: "{userprograms}\H Suite\ToDoHWork2"; Filename: "{app}\Tasks\ToDoHWork2.exe"; WorkingDir: "{app}\Tasks"
Name: "{userprograms}\H Suite\H.Drop"; Filename: "{app}\Center\H.Center.exe"; Parameters: "drop"
Name: "{userprograms}\H Suite\H.Clipboard"; Filename: "{app}\Center\H.Center.exe"; Parameters: "clipboard"
Name: "{userprograms}\H Suite\H.Gallery"; Filename: "{app}\Center\H.Center.exe"; Parameters: "gallery"
Name: "{userprograms}\H Suite\H.Remote"; Filename: "{app}\Center\H.Center.exe"; Parameters: "remote"
Name: "{userprograms}\H Suite\H.Storage"; Filename: "{app}\Center\H.Center.exe"; Parameters: "storage"
[Run]
Filename: "{app}\Center\H.Center.exe"; Description: "Open H Suite"; Flags: postinstall nowait skipifsilent