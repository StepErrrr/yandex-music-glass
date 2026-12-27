[Setup]
AppId=YandexMusicGlass
AppName=Yandex Music Glass
AppVersion=0.1.0-beta.1
VersionInfoVersion=0.1.0.1
DefaultDirName={localappdata}\Programs\YandexMusicGlass
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes
UninstallDisplayIcon={app}\YandexMusicGlass.exe
SetupIconFile=..\assets\glass.ico
OutputDir=..\dist
OutputBaseFilename=YandexMusicGlass-Setup-x64
Compression=lzma2/fast
SolidCompression=yes
WizardStyle=modern
AppMutex=Local\YandexMusicGlass-beta
CloseApplications=no

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"

[CustomMessages]
english.Startup=Start at sign-in
russian.Startup=Запускать при входе в Windows

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
Name: "startup"; Description: "{cm:Startup}"; Flags: unchecked

[Files]
Source: "..\dist\portable\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{userprograms}\Yandex Music Glass"; Filename: "{app}\YandexMusicGlass.exe"
Name: "{userdesktop}\Yandex Music Glass"; Filename: "{app}\YandexMusicGlass.exe"; Tasks: desktopicon

[Registry]
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueType: string; ValueName: "YandexMusicGlass"; ValueData: """{app}\YandexMusicGlass.exe"""; Tasks: startup

[Code]
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Value: String;
begin
  if CurUninstallStep = usUninstall then
    if RegQueryStringValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'YandexMusicGlass', Value) then
      if CompareText(Value, '"' + ExpandConstant('{app}\YandexMusicGlass.exe') + '"') = 0 then
        RegDeleteValue(HKCU, 'Software\Microsoft\Windows\CurrentVersion\Run', 'YandexMusicGlass');
end;

[Run]
Filename: "{app}\YandexMusicGlass.exe"; Description: "{cm:LaunchProgram,Yandex Music Glass}"; Flags: nowait postinstall skipifsilent
