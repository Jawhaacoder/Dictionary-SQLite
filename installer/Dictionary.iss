; Compile using Inno Setup 6. Build-Setup.bat builds, tests and packages the app.
[Setup]
AppId={{ACB780D0-E990-4CBC-8812-51CB5D6AD5C1}
AppName=Толь бичиг
AppVersion=1.0.0
AppPublisher=Jawhaacoder
AppPublisherURL=https://github.com/Jawhaacoder/dictionary
DefaultDirName={localappdata}\Programs\JawhaaDictionary
DisableDirPage=yes
DefaultGroupName=Толь бичиг
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
OutputDir=..\installer-output
OutputBaseFilename=Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
UninstallDisplayIcon={app}\dictionary.exe
CloseApplications=yes
RestartApplications=no
SetupLogging=yes

[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked

[Files]
Source: "..\publish\*"; DestDir: "{app}"; Excludes: "dict.db,*.db-journal,*.db-wal,*.db-shm,*.pdb"; Flags: ignoreversion recursesubdirs createallsubdirs
; Preserve the user's words on reinstall, upgrade and uninstall.
Source: "..\Dictionary\dict.db"; DestDir: "{app}"; Flags: onlyifdoesntexist uninsneveruninstall

[Icons]
Name: "{userprograms}\Толь бичиг"; Filename: "{app}\dictionary.exe"; WorkingDir: "{app}"
Name: "{userdesktop}\Толь бичиг"; Filename: "{app}\dictionary.exe"; WorkingDir: "{app}"; Tasks: desktopicon

[Run]
Filename: "{app}\dictionary.exe"; Description: "Launch dictionary"; Flags: nowait postinstall skipifsilent

[Code]
function InitializeSetup(): Boolean;
var
  ReleaseVersion: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', ReleaseVersion);
  if Result then
    Result := ReleaseVersion >= 528040;
  if not Result then
    MsgBox('.NET Framework 4.8 or newer is required. Install it from https://dotnet.microsoft.com/download/dotnet-framework/net48 and run Setup again.', mbError, MB_OK);
end;
