#define AppName "Notarium"
#define AppVersion "1.1.1"
[Setup]
AppId=Notarium.Desktop
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Notarium
AppPublisherURL=https://github.com/claudarpino/Notarium
DefaultDirName={localappdata}\Programs\Notarium Desktop
DefaultGroupName=Notarium
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\setup
OutputBaseFilename=Notarium-1.1.1-Setup-win-x64
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\Notarium.App.exe
CloseApplications=yes
RestartApplications=no
ChangesAssociations=yes
SetupIconFile=Notarium.ico
[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
[Tasks]
Name: "desktopicon"; Description: "Crear un acceso directo en el escritorio"; GroupDescription: "Accesos directos:"
Name: "associate"; Description: "Registrar Notarium para abrir archivos .notarium"; GroupDescription: "Asociaciones de archivos:"
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Install-Notarium.ps1,Uninstall-Notarium.ps1"
[Icons]
Name: "{userprograms}\Notarium"; Filename: "{app}\Notarium.App.exe"; WorkingDir: "{app}"; IconFilename: "{app}\Notarium.ico"
Name: "{userdesktop}\Notarium"; Filename: "{app}\Notarium.App.exe"; WorkingDir: "{app}"; IconFilename: "{app}\Notarium.ico"; Tasks: desktopicon
[Registry]
Root: HKCU; Subkey: "Software\Classes\Notarium.Score"; ValueType: string; ValueName: ""; ValueData: "Partitura Notarium"; Flags: uninsdeletekey; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Notarium.Score\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Notarium.ico"; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Notarium.Score\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\Notarium.App.exe"" ""%1"""; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\.notarium\OpenWithProgids"; ValueType: string; ValueName: "Notarium.Score"; ValueData: ""; Flags: uninsdeletevalue; Tasks: associate
[Run]
Filename: "{app}\Notarium.App.exe"; Description: "Ejecutar Notarium"; Flags: nowait postinstall skipifsilent
