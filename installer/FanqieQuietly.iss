#define AppName "番茄静读"
#define AppVersion "0.1.0"

[Setup]
AppId={{7A2043BE-1215-43C6-A18C-254E74409265}
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Zoeywyt
DefaultDirName={localappdata}\Programs\FanqieQuietly
DefaultGroupName={#AppName}
OutputDir=..\dist
OutputBaseFilename=FanqieQuietly-Setup-win-x64
Compression=lzma2
SolidCompression=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\FanqieQuietly.exe
CloseApplications=yes

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#AppName}"; Filename: "{app}\FanqieQuietly.exe"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\FanqieQuietly.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "快捷方式:"

[Run]
Filename: "{app}\FanqieQuietly.exe"; Description: "运行{#AppName}"; Flags: nowait postinstall skipifsilent
