; Inno Setup Script for AEGIS Rock/Ore Properties Analyzer
; Version 2.0 - May 2026
; .NET Framework 4.7.2 Application

#define MyAppName "AEGIS Rock/Ore Properties Analyzer"
#define MyAppVersion "2.0"
#define MyAppPublisher "AEGIS Software"
#define MyAppURL "https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026"
#define MyAppExeName "RockOrePropertiesDatabase.exe"
#define MyAppDescription "Rock and Ore Mechanical Properties Database with AI Estimation"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
; Do not use the same AppId value in installers for other applications.
AppId={{8F4A9C2D-1B5E-4F3A-9D8C-7E2A4B6F9C1D}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppVerName={#MyAppName} {#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
LicenseFile=..\LICENSE.txt
InfoBeforeFile=..\INSTALLER_README.txt
OutputDir=Output
OutputBaseFilename=AEGIS_RockOrePropertiesAnalyzer_v{#MyAppVersion}_Setup
; SetupIconFile=..\Resources\app_icon.ico
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}
VersionInfoVersion={#MyAppVersion}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppDescription}
VersionInfoCopyright=Copyright (C) 2026 {#MyAppPublisher}

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked
Name: "quicklaunchicon"; Description: "{cm:CreateQuickLaunchIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked; OnlyBelowVersion: 6.1; Check: not IsAdminInstallMode

[Files]
; Main application executable
Source: "..\bin\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\bin\Release\RockOrePropertiesDatabase.exe.config"; DestDir: "{app}"; Flags: ignoreversion

; SQLite dependencies
Source: "..\bin\Release\System.Data.SQLite.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "..\bin\Release\System.Data.SQLite.xml"; DestDir: "{app}"; Flags: ignoreversion

; Help documentation (entire Help folder with subdirectories)
Source: "..\bin\Release\Help\*"; DestDir: "{app}\Help"; Flags: ignoreversion recursesubdirs createallsubdirs

; Documentation files
Source: "..\USER_GUIDE.md"; DestDir: "{app}\Documentation"; Flags: ignoreversion
Source: "..\INSTALLER_README.md"; DestDir: "{app}\Documentation"; Flags: ignoreversion isreadme
Source: "..\Help_Source\FORMULA_REFERENCE.md"; DestDir: "{app}\Documentation"; Flags: ignoreversion
Source: "..\HELP_SYSTEM_STATUS.md"; DestDir: "{app}\Documentation"; Flags: ignoreversion

; Database file (will be created by app if not present, but include empty template)
; Source: "..\Database\RockOreProperties.db"; DestDir: "{userappdata}\{#MyAppName}\Database"; Flags: onlyifdoesntexist uninsneveruninstall

; NOTE: Don't use "Flags: ignoreversion" on any shared system files

[Dirs]
; Create application data directory for user-specific database
Name: "{userappdata}\{#MyAppName}"; Permissions: users-full
Name: "{userappdata}\{#MyAppName}\Database"; Permissions: users-full
Name: "{app}\Help"

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "{#MyAppDescription}"
Name: "{group}\User Guide"; Filename: "{app}\Documentation\USER_GUIDE.md"; Comment: "Open User Guide"
Name: "{group}\Help Documentation"; Filename: "{app}\Help\index.htm"; Comment: "Open DrExplain Help System"
Name: "{group}\Formula Reference"; Filename: "{app}\Documentation\FORMULA_REFERENCE.md"; Comment: "Mathematical Formulas Reference"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; Comment: "{#MyAppDescription}"
Name: "{userappdata}\Microsoft\Internet Explorer\Quick Launch\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: quicklaunchicon

[Run]
; Check for .NET Framework 4.7.2 or later
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Code]
// Check if .NET Framework 4.7.2 or later is installed
function IsDotNetInstalled(): Boolean;
var
  Release: Cardinal;
begin
  // Check registry for .NET Framework 4.7.2 or later
  // Release value for .NET 4.7.2 is 461808 or greater
  Result := RegQueryDWordValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Release);
  if Result then
    Result := (Release >= 461808);
end;

function InitializeSetup(): Boolean;
begin
  Result := True;

  if not IsDotNetInstalled() then
  begin
    MsgBox('This application requires Microsoft .NET Framework 4.7.2 or later.' + #13#10#13#10 +
           'Please install .NET Framework 4.7.2 from:' + #13#10 +
           'https://dotnet.microsoft.com/download/dotnet-framework/net472' + #13#10#13#10 +
           'Setup will now exit.', mbError, MB_OK);
    Result := False;
  end;
end;

[UninstallDelete]
; Clean up user data (optional - uncomment if you want to remove user database on uninstall)
; Type: filesandordirs; Name: "{userappdata}\{#MyAppName}"

[Messages]
; Custom messages
WelcomeLabel2=This will install [name/ver] on your computer.%n%nThe AEGIS Rock/Ore Properties Analyzer is a comprehensive tool for geological engineers to analyze rock and ore mechanical properties with AI-powered estimation.%n%nIt is recommended that you close all other applications before continuing.
