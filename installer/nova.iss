[Setup]
AppId={{6C1E5B7A-3F4D-4E59-9C2B-8A1D0F7E4B21}
AppName=NOVA Desktop
AppVersion=0.1.0
AppPublisher=Vortan Systems
DefaultDirName={autopf}\NOVA Desktop
DefaultGroupName=NOVA Desktop
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\dist
OutputBaseFilename=NOVA-Desktop-Setup
Compression=lzma2
SolidCompression=yes
UninstallDisplayIcon={app}\NovaDesktop.exe

[Tasks]
Name: desktopicon; Description: "Criar atalho na área de trabalho"; Flags: unchecked

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{group}\NOVA Desktop"; Filename: "{app}\NovaDesktop.exe"
Name: "{autodesktop}\NOVA Desktop"; Filename: "{app}\NovaDesktop.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\NovaDesktop.exe"; Description: "Abrir o NOVA Desktop"; Flags: nowait postinstall skipifsilent
