#define MyAppName "Aster Desktop"
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0.0"
#endif
#define MyAppExeName "Aster.Desktop.exe"
#define PublishDir "..\artifacts\publish\windows-net481"
[Setup]
AppId={{A4D1B0B8-8A0E-4E56-9A62-6D98E4A1F2C7}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Aster Desktop
DefaultDirName={autopf}\Aster Desktop
DefaultGroupName=Aster Desktop
DisableProgramGroupPage=yes
OutputDir=..\artifacts\publish
OutputBaseFilename=Aster-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64
UninstallDisplayIcon={app}\{#MyAppExeName}
CloseApplications=yes
RestartApplications=yes
VersionInfoVersion={#MyAppVersion}
VersionInfoProductName=Aster Desktop
VersionInfoCompany=Aster Desktop
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; GroupDescription: "Additional shortcuts:"; Flags: unchecked
[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
[Icons]
Name: "{group}\Aster Desktop"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\Aster Desktop"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Launch Aster Desktop"; Flags: postinstall nowait; Check: ShouldLaunchAster
[Code]
function ShouldLaunchAster(): Boolean;
begin
  Result := (not WizardSilent) or (ExpandConstant('{param:ASTERUPDATE|0}') = '1');
end;
function IsDotNet481Installed(): Boolean;
var
  ReleaseValue: Cardinal;
begin
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', ReleaseValue)
    and (ReleaseValue >= 533320);
end;
function InitializeSetup(): Boolean;
begin
  Result := IsDotNet481Installed();
  if not Result then
    MsgBox('.NET Framework 4.8.1 is required. Install it from https://dotnet.microsoft.com/download/dotnet-framework/net481, restart this installer, and try again.', mbError, MB_OK);
end;
