; Inno Setup Script for Rock Ore Properties Database
; Based on BlastTimingCalculator installer template
; Generated for x64 architecture

#define MyAppName "Rock Ore Properties Database"
#define MyAppVersion "2.0.2"
#define MyAppPublisher "Chris Preston P.Eng., MCP"
#define MyAppExeName "RockOrePropertiesDatabase.exe"
#define MyAppURL "https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026"
#define MyAppCopyright "Copyright (c) 2026 Chris Preston P.Eng., MCP"

[Setup]
; NOTE: The value of AppId uniquely identifies this application.
AppId={{121AAB15-FBA4-44EF-A93C-126176A9B29B}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}
AppCopyright={#MyAppCopyright}
VersionInfoCompany={#MyAppPublisher}
VersionInfoDescription={#MyAppName}
VersionInfoCopyright={#MyAppCopyright}
VersionInfoProductName={#MyAppName}
VersionInfoProductVersion={#MyAppVersion}
DefaultDirName={commonpf}\{#MyAppName}
DefaultGroupName={#MyAppName}
AllowNoIcons=yes
OutputDir=Installer
OutputBaseFilename=RockOrePropertiesDatabase_Setup_v{#MyAppVersion}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=admin
ArchitecturesInstallIn64BitMode=x64compatible
ArchitecturesAllowed=x64compatible
UninstallDisplayIcon={app}\{#MyAppExeName}
DisableProgramGroupPage=yes
UsePreviousAppDir=yes
ChangesAssociations=yes
DisableWelcomePage=no
ShowLanguageDialog=auto

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"

[Files]
Source: "bin\x64\Release\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "bin\x64\Release\*.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.xml"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\x64\*"; DestDir: "{app}\x64"; Flags: ignoreversion recursesubdirs
Source: "bin\x64\Release\x86\*"; DestDir: "{app}\x86"; Flags: ignoreversion recursesubdirs
Source: "RockData.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
Source: "RockData_Template.db"; DestDir: "{app}"; Flags: ignoreversion skipifsourcedoesntexist
; DrExplain Help files
Source: "bin\x64\Release\Help\*"; DestDir: "{app}\Help"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Help"; Filename: "{app}\Help\index.htm"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runasoriginaluser

[Code]
// Check if application is already installed
function IsAppInstalled(): Boolean;
var
  UninstallKey: String;
begin
  // Check if the application is registered in Windows Uninstall registry
  UninstallKey := 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#SetupSetting("AppId")}_is1';
  Result := RegKeyExists(HKEY_LOCAL_MACHINE, UninstallKey) or 
            RegKeyExists(HKEY_CURRENT_USER, UninstallKey);
end;

// Get the uninstaller path from registry
function GetUninstallerPath(): String;
var
  UninstallKey: String;
  UninstallPath: String;
begin
  Result := '';
  UninstallKey := 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#SetupSetting("AppId")}_is1';

  // Try HKEY_LOCAL_MACHINE first (all users install)
  if RegQueryStringValue(HKEY_LOCAL_MACHINE, UninstallKey, 'UninstallString', UninstallPath) then
  begin
    Result := UninstallPath;
  end
  // Try HKEY_CURRENT_USER (per-user install)
  else if RegQueryStringValue(HKEY_CURRENT_USER, UninstallKey, 'UninstallString', UninstallPath) then
  begin
    Result := UninstallPath;
  end;
end;

// Uninstall existing version
function UninstallExistingVersion(): Boolean;
var
  UninstallPath: String;
  ResultCode: Integer;
begin
  Result := True;
  UninstallPath := GetUninstallerPath();

  if UninstallPath <> '' then
  begin
    // Remove quotes if present
    UninstallPath := RemoveQuotes(UninstallPath);

    // Run the uninstaller silently
    if Exec(UninstallPath, '/SILENT /NORESTART', '', SW_HIDE, ewWaitUntilTerminated, ResultCode) then
    begin
      Result := (ResultCode = 0);
      // Wait a bit for uninstaller to complete
      if Result then
        Sleep(1000);
    end
    else
      Result := False;
  end;
end;

// Handle upgrade scenario - called before installation begins
function InitializeSetup(): Boolean;
var
  Response: Integer;
begin
  Result := True;

  // Check if app is already installed
  if IsAppInstalled() then
  begin
    Response := MsgBox(
      'A previous version of ' + '{#MyAppName}' + ' is already installed.' + #13#10 + #13#10 +
      'What would you like to do?' + #13#10 + #13#10 +
      'YES    = Uninstall the existing version first (RECOMMENDED)' + #13#10 +
      'NO     = Install over the existing version' + #13#10 +
      'CANCEL = Cancel installation' + #13#10 + #13#10 +
      'Note: If you choose YES, the existing version will be removed before installing.',
      mbConfirmation,
      MB_YESNOCANCEL);

    case Response of
      IDYES: 
        begin
          // User wants to uninstall first
          if MsgBox(
            'The existing installation will now be removed.' + #13#10 + #13#10 +
            'Your rock/ore database and saved files will NOT be deleted.' + #13#10 + #13#10 +
            'Click OK to continue with uninstallation.',
            mbInformation,
            MB_OKCANCEL) = IDOK then
          begin
            if not UninstallExistingVersion() then
            begin
              MsgBox(
                'Failed to uninstall the existing version automatically.' + #13#10 + #13#10 +
                'Please uninstall manually from Windows Settings > Apps & Features,' + #13#10 +
                'then run this installer again.',
                mbError,
                MB_OK);
              Result := False;
            end
            else
            begin
              MsgBox(
                'Existing version has been successfully removed!' + #13#10 + #13#10 +
                'Click Next to continue with the new installation.',
                mbInformation,
                MB_OK);
            end;
          end
          else
          begin
            Result := False; // User cancelled
          end;
        end;

      IDNO:
        begin
          // User wants to install over existing version
          MsgBox(
            'The new version will be installed over the existing installation.' + #13#10 + #13#10 +
            'Your settings and data will be preserved.' + #13#10 + #13#10 +
            'Click Next to continue.',
            mbInformation,
            MB_OK);
        end;

      IDCANCEL:
        begin
          // User cancelled installation
          Result := False;
        end;
    end;
  end;
end;

// Show completion message
procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
  begin
    MsgBox('Installation Complete!' + #13#10 + #13#10 +
           '{#MyAppName} has been installed successfully.' + #13#10 + #13#10 +
           'You can now start analyzing rock and ore properties!',
           mbInformation, MB_OK);
  end;
end;
