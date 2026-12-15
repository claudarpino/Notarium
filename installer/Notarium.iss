#define AppName "Calderón Studio"
#define AppVersion "1.1.1"
[Setup]
AppId=Notarium.Desktop
AppName={#AppName}
AppVersion={#AppVersion}
AppPublisher=Calderón Studio
AppPublisherURL=https://github.com/claudarpino/Notarium
DefaultDirName={localappdata}\Programs\Notarium Desktop
DefaultGroupName=Calderón Studio
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\setup
OutputBaseFilename=Calderon-Studio-1.1.1-Setup-win-x64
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
Name: "associate"; Description: "Registrar Calderón Studio para abrir archivos .notarium"; GroupDescription: "Asociaciones de archivos:"
[Files]
Source: "..\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "Install-Notarium.ps1,Uninstall-Notarium.ps1"
[Icons]
Name: "{userprograms}\Calderón Studio"; Filename: "{app}\Notarium.App.exe"; WorkingDir: "{app}"; IconFilename: "{app}\Notarium.ico"
Name: "{userdesktop}\Calderón Studio"; Filename: "{app}\Notarium.App.exe"; WorkingDir: "{app}"; IconFilename: "{app}\Notarium.ico"; Tasks: desktopicon
[Registry]
Root: HKCU; Subkey: "Software\Classes\.notarium"; ValueType: string; ValueName: ""; ValueData: "Notarium.Score"; Flags: createvalueifdoesntexist uninsdeletevalue; Tasks: associate; Check: CanRegisterDefault
Root: HKCU; Subkey: "Software\Classes\Applications\Notarium.App.exe"; ValueType: string; ValueName: "FriendlyAppName"; ValueData: "Calderón Studio"; Flags: uninsdeletekey; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Applications\Notarium.App.exe\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\Notarium.App.exe"" ""%1"""; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Applications\Notarium.App.exe\SupportedTypes"; ValueType: string; ValueName: ".notarium"; ValueData: ""; Tasks: associate
Root: HKCU; Subkey: "Software\CalderonStudio\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "Calderón Studio"; Flags: uninsdeletekey; Tasks: associate
Root: HKCU; Subkey: "Software\CalderonStudio\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "Editor de partituras"; Tasks: associate
Root: HKCU; Subkey: "Software\CalderonStudio\Capabilities\FileAssociations"; ValueType: string; ValueName: ".notarium"; ValueData: "Notarium.Score"; Tasks: associate
Root: HKCU; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "Calderón Studio"; ValueData: "Software\CalderonStudio\Capabilities"; Flags: uninsdeletevalue; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Notarium.Score"; ValueType: string; ValueName: ""; ValueData: "Partitura Calderón Studio"; Flags: uninsdeletekey; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Notarium.Score\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\Notarium.ico"; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\Notarium.Score\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\Notarium.App.exe"" ""%1"""; Tasks: associate
Root: HKCU; Subkey: "Software\Classes\.notarium\OpenWithProgids"; ValueType: string; ValueName: "Notarium.Score"; ValueData: ""; Flags: uninsdeletevalue; Tasks: associate
[Run]
Filename: "{app}\Notarium.App.exe"; Description: "Ejecutar Calderón Studio"; Flags: nowait postinstall skipifsilent

[Code]
function CanRegisterDefault: Boolean;
var Existing: String;
begin
  Result := not RegQueryStringValue(HKCR, '.notarium', '', Existing);
end;
