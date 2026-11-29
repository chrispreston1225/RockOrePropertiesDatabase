; Inno Setup Script for Rock Ore Properties Database
; Generated: 2026-04-30
; Requires the .NET 8 Windows Desktop Runtime
; This script creates an installer with full uninstaller support

#define MyAppName "Rock Ore Properties Database"
#define MyAppVersion "1.0.0.0"
#define MyAppPublisher "AEGIS"
#define MyAppExeName "RockOrePropertiesDatabase.exe"
#define MyAppURL "https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same AppId value in installers for other applications.
AppId={{121AAB15-FBA4-44EF-A93C-126176A9B29B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=
InfoBeforeFile=
InfoAfterFile=
OutputDir=.\Installer
OutputBaseFilename=RockOrePropertiesDatabase_Setup_v{#MyAppVersion}
SetupIconFile=AEGIS.ico
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
; Uninstall settings
UninstallDisplayIcon={app}\{#MyAppExeName}
UninstallDisplayName={#MyAppName}
CreateUninstallRegKey=yes
; Privileges
PrivilegesRequired=admin
PrivilegesRequiredOverridesAllowed=dialog

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1; Check: not IsAdminInstallMode

[Files]
; Main executable and .NET deployment files
Source: "bin\x64\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.json"; DestDir: "{app}"; Flags: ignoreversion
; Application icon
Source: "AEGIS.ico"; DestDir: "{app}"; Flags: ignoreversion
; Configuration files
Source: "bin\x64\Release\*.config"; DestDir: "{app}"; Flags: ignoreversion
; SQLite managed and native dependencies
Source: "bin\x64\Release\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\runtimes\*"; DestDir: "{app}\runtimes"; Flags: ignoreversion recursesubdirs createallsubdirs
; SQLite databases
Source: "RockData.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "RockData_Template.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
; Help documentation
Source: "bin\x64\Release\Help\*"; DestDir: "{app}\Help"; Flags: ignoreversion recursesubdirs createallsubdirs
; Other managed DLLs from the build output root
Source: "bin\x64\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
; NOTE: Don't use "Flags: ignoreversion" on any shared system files

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runasoriginaluser

[UninstallDelete]
; Clean up any generated files during uninstall
Type: files; Name: "{app}\*.log"
Type: files; Name: "{app}\*.tmp"
Type: dirifempty; Name: "{app}\Help"
Type: dirifempty; Name: "{app}\x64"
Type: dirifempty; Name: "{app}"

[Code]
function IsDotNet8DesktopInstalled(): Boolean;
var
  ResultCode: Integer;
begin
  Result := Exec(ExpandConstant('{cmd}'),
    '/C dotnet --list-runtimes 2>nul | findstr /B /C:"Microsoft.WindowsDesktop.App 8." >nul',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;

  if not IsDotNet8DesktopInstalled() then
  begin
    MsgBox('This application requires the .NET 8 Windows Desktop Runtime (x64).' + #13#10#13#10 +
           'Download and install it from:' + #13#10 +
           'https://dotnet.microsoft.com/download/dotnet/8.0' + #13#10#13#10 +
           'Setup will now exit.', mbError, MB_OK);
    Result := False;
  end;
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    // Any post-install actions can be added here
  end;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  AppDataPath: string;
  DatabasePath: string;
begin
  if CurUninstallStep = usUninstall then
  begin
    // Get the correct AppData path where the database is stored
    AppDataPath := ExpandConstant('{userappdata}\RockOrePropertiesDatabase');
    DatabasePath := AppDataPath + '\RockData.db';

    // Ask user if they want to keep their database
    if FileExists(DatabasePath) then
    begin
      if MsgBox('Do you want to keep your database file?' + #13#10 + 'Location: ' + DatabasePath, mbConfirmation, MB_YESNO) = IDNO then
      begin
        DeleteFile(DatabasePath);
        // Remove the directory if it's empty
        RemoveDir(AppDataPath);
      end;
    end;
  end;
end;
