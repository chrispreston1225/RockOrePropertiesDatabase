; Inno Setup Script for Rock Ore Properties Database
; Based on BlastTimingCalculator installer template
; Generated for x64 architecture

#define MyAppName "Rock Ore Properties Database"
#define MyAppVersion "2.1.1"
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
Source: "bin\x64\Release\*.dll"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.config"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.json"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\*.xml"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\runtimes\*"; DestDir: "{app}\runtimes"; Flags: ignoreversion recursesubdirs createallsubdirs
; Database files - REQUIRED (will fail build if missing)
Source: "bin\x64\Release\RockData.db"; DestDir: "{app}"; Flags: ignoreversion
Source: "bin\x64\Release\RockData_Template.db"; DestDir: "{app}"; Flags: ignoreversion
; DrExplain Help files
Source: "bin\x64\Release\Help\*"; DestDir: "{app}\Help"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
; Start Menu shortcuts - visible in both Start Menu and Windows Search
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "Launch {#MyAppName}"; WorkingDir: "{app}"
Name: "{autoprograms}\{#MyAppName} Help"; Filename: "{app}\Help\index.htm"; Comment: "View {#MyAppName} Help Documentation"
Name: "{autoprograms}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"; Comment: "Uninstall {#MyAppName}"

; Legacy Start Menu group (for compatibility with older Windows versions)
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Comment: "Launch {#MyAppName}"; WorkingDir: "{app}"
Name: "{group}\Help"; Filename: "{app}\Help\index.htm"; Comment: "View Help Documentation"
Name: "{group}\{cm:UninstallProgram,{#MyAppName}}"; Filename: "{uninstallexe}"

; Desktop shortcut (optional)
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; Comment: "Launch {#MyAppName}"; WorkingDir: "{app}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent runasoriginaluser

[Code]
function IsDotNet8DesktopInstalled(): Boolean;
var
  ResultCode: Integer;
begin
  Result := Exec(ExpandConstant('{cmd}'),
    '/C dotnet --list-runtimes 2>nul | findstr /B /C:"Microsoft.WindowsDesktop.App 8." >nul',
    '', SW_HIDE, ewWaitUntilTerminated, ResultCode) and (ResultCode = 0);
end;

// Helper function to convert boolean to string
function BoolToStr(Value: Boolean): String;
begin
  if Value then
    Result := 'True'
  else
    Result := 'False';
end;

// Check if application is already installed
function IsAppInstalled(): Boolean;
var
  UninstallKey: String;
  FoundInLM: Boolean;
  FoundInCU: Boolean;
begin
  // Check if the application is registered in Windows Uninstall registry
  UninstallKey := 'Software\Microsoft\Windows\CurrentVersion\Uninstall\{#SetupSetting("AppId")}_is1';

  FoundInLM := RegKeyExists(HKEY_LOCAL_MACHINE, UninstallKey);
  FoundInCU := RegKeyExists(HKEY_CURRENT_USER, UninstallKey);

  Log('IsAppInstalled: Checking registry key: ' + UninstallKey);
  Log('IsAppInstalled: Found in HKEY_LOCAL_MACHINE: ' + BoolToStr(FoundInLM));
  Log('IsAppInstalled: Found in HKEY_CURRENT_USER: ' + BoolToStr(FoundInCU));

  Result := FoundInLM or FoundInCU;

  Log('IsAppInstalled: Result = ' + BoolToStr(Result));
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
  UninstallPath: String;
begin
  Result := True;

  if not IsDotNet8DesktopInstalled() then
  begin
    MsgBox(
      'This application requires the .NET 8 Windows Desktop Runtime (x64).' + #13#10#13#10 +
      'Download and install it from:' + #13#10 +
      'https://dotnet.microsoft.com/download/dotnet/8.0' + #13#10#13#10 +
      'Setup will now exit.',
      mbError,
      MB_OK);
    Result := False;
    Exit;
  end;

  // DEBUG: Log detection attempt
  Log('InitializeSetup: Checking for previous installation...');

  // Check if app is already installed
  if IsAppInstalled() then
  begin
    UninstallPath := GetUninstallerPath();
    Log('InitializeSetup: Previous installation FOUND at: ' + UninstallPath);

    Response := MsgBox(
      'A previous version of ' + '{#MyAppName}' + ' is already installed.' + #13#10 + #13#10 +
      '⚠️  IMPORTANT: To avoid installation issues, it is STRONGLY RECOMMENDED' + #13#10 +
      'to uninstall the old version first.' + #13#10 + #13#10 +
      'What would you like to do?' + #13#10 + #13#10 +
      '✓ YES    = Uninstall old version first (RECOMMENDED)' + #13#10 +
      '   NO     = Install over existing version (may cause issues)' + #13#10 +
      '   CANCEL = Cancel installation' + #13#10 + #13#10 +
      'Note: Your saved rock/ore database will NOT be deleted.',
      mbConfirmation,
      MB_YESNOCANCEL or MB_DEFBUTTON1);

    case Response of
      IDYES: 
        begin
          // User wants to uninstall first
          if MsgBox(
            'The existing installation will now be removed.' + #13#10 + #13#10 +
            '✓ Your rock/ore database (AppData folder) will be PRESERVED' + #13#10 +
            '✓ All saved records will remain intact' + #13#10 +
            '✓ Only the program files will be removed' + #13#10 + #13#10 +
            'Click OK to continue with uninstallation.',
            mbInformation,
            MB_OKCANCEL) = IDOK then
          begin
            // Show progress
            MsgBox(
              'Uninstalling previous version...' + #13#10 + #13#10 +
              'This may take a few seconds. Please wait.',
              mbInformation,
              MB_OK);

            if not UninstallExistingVersion() then
            begin
              MsgBox(
                'Failed to uninstall the existing version automatically.' + #13#10 + #13#10 +
                'Please uninstall manually:' + #13#10 +
                '1. Open Windows Settings' + #13#10 +
                '2. Go to Apps & Features' + #13#10 +
                '3. Find "Rock Ore Properties Database"' + #13#10 +
                '4. Click Uninstall' + #13#10 + #13#10 +
                'Then run this installer again.',
                mbError,
                MB_OK);
              Result := False;
            end
            else
            begin
              MsgBox(
                '✓ Previous version successfully removed!' + #13#10 + #13#10 +
                'Your database and saved records are safe.' + #13#10 + #13#10 +
                'Click Next to install the new version.',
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
            '⚠️  WARNING: Installing over an existing version may cause issues!' + #13#10 + #13#10 +
            'Possible problems:' + #13#10 +
            '• Database files may not update properly' + #13#10 +
            '• Old program files may conflict with new ones' + #13#10 +
            '• Settings may not migrate correctly' + #13#10 + #13#10 +
            'If you experience issues after installation, please:' + #13#10 +
            '1. Uninstall the application' + #13#10 +
            '2. Delete folder: C:\Program Files\Rock Ore Properties Database\' + #13#10 +
            '3. Run this installer again' + #13#10 + #13#10 +
            'Click OK to continue with installation over existing version.',
            mbInformation,
            MB_OK);
        end;

      IDCANCEL:
        begin
          // User cancelled installation
          Result := False;
        end;
    end;
  end
  else
  begin
    // No previous installation found
    Log('InitializeSetup: No previous installation detected. Proceeding with fresh install.');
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
