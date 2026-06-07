# Start Menu & Taskbar Visibility Guide

## Overview
The Rock Ore Properties Database installer has been configured to ensure maximum visibility in Windows 10/11 Start Menu and taskbar search.

## What's Installed

### Start Menu Shortcuts
The installer creates shortcuts in the following locations:

1. **Main Programs Folder** (Windows 10/11)
   - Location: `C:\ProgramData\Microsoft\Windows\Start Menu\Programs\`
   - Shortcuts:
     - `Rock Ore Properties Database.lnk` - Main application
     - `Rock Ore Properties Database Help.lnk` - Help documentation
     - `Uninstall Rock Ore Properties Database.lnk` - Uninstaller

2. **User Start Menu** (Legacy support)
   - Location: `%AppData%\Microsoft\Windows\Start Menu\Programs\Rock Ore Properties Database\`
   - Contains the same shortcuts for compatibility with older Windows versions

### Desktop Shortcut (Optional)
- Location: User's Desktop
- Created only if user selects this option during installation

## How Users Access the Application

### Windows 10/11 Start Menu
1. **Click Start Menu** or press Windows key
2. **Type** "Rock" or "Rock Ore" or "Properties Database"
3. The application will appear in search results
4. Click to launch

### Pin to Taskbar
1. **Open Start Menu** and search for "Rock Ore Properties Database"
2. **Right-click** on the application
3. Select **"Pin to taskbar"**
4. The app icon will appear on the taskbar for quick access

### Pin to Start
1. **Open Start Menu** and search for "Rock Ore Properties Database"
2. **Right-click** on the application
3. Select **"Pin to Start"**
4. The app tile will appear in the Start Menu tiles

## Troubleshooting

### Shortcuts Not Appearing in Start Menu

**Solution 1: Restart Windows Explorer**
1. Press `Ctrl+Shift+Esc` to open Task Manager
2. Find "Windows Explorer" in the Processes tab
3. Right-click → "Restart"
4. Wait 5-10 seconds for Explorer to reload

**Solution 2: Rebuild Icon Cache**
1. Open Command Prompt as Administrator
2. Run these commands:
   ```batch
   taskkill /f /im explorer.exe
   cd /d %userprofile%\AppData\Local
   attrib -h IconCache.db
   del IconCache.db
   start explorer.exe
   ```

**Solution 3: Manual Index Rebuild**
1. Open Windows Settings
2. Go to **Search** → **Searching Windows**
3. Click **Advanced Search Indexer Settings**
4. Click **Advanced** → **Rebuild**

### Application Not Found in Search

**Solution: Add Program Files to Search Index**
1. Open Windows Settings
2. Go to **Search** → **Searching Windows**
3. Click **Advanced Search Indexer Settings**
4. Click **Modify**
5. Ensure **Start Menu** is checked
6. Click **OK**

### Icon Not Showing Correctly

**Solution: Use AEGIS.ico from installation**
1. Navigate to: `C:\Program Files\Rock Ore Properties Database\`
2. Right-click the shortcut → **Properties**
3. Click **Change Icon**
4. Browse to: `C:\Program Files\Rock Ore Properties Database\AEGIS.ico`
5. Click **OK** → **Apply**

## Installer Configuration Details

### INNO Setup Script Settings

The installer uses these key configurations for Start Menu visibility:

```pascal
[Icons]
; Start Menu shortcuts - visible in both Start Menu and Windows Search
Name: "{autoprograms}\{#MyAppName}"; 
      Filename: "{app}\{#MyAppExeName}"; 
      Comment: "Launch {#MyAppName}"; 
      WorkingDir: "{app}"

; Legacy Start Menu group (for compatibility)
Name: "{group}\{#MyAppName}"; 
      Filename: "{app}\{#MyAppExeName}"; 
      Comment: "Launch {#MyAppName}"; 
      WorkingDir: "{app}"

; Desktop shortcut (optional)
Name: "{autodesktop}\{#MyAppName}"; 
      Filename: "{app}\{#MyAppExeName}"; 
      Tasks: desktopicon; 
      Comment: "Launch {#MyAppName}"; 
      WorkingDir: "{app}"
```

### Key Points

- **{autoprograms}**: Creates shortcuts in the common Start Menu Programs folder
- **{group}**: Creates a program group folder (for backward compatibility)
- **Comment**: Provides tooltip text when hovering over shortcuts
- **WorkingDir**: Ensures the application runs with correct working directory

## User Instructions for Distribution

Include these instructions when distributing the installer:

---

### How to Install

1. **Run the installer** (RockOrePropertiesDatabase_Setup_v2.1.1.exe)
2. Follow the installation wizard
3. Choose installation options:
   - Create desktop shortcut (optional)
4. Click **Install**

### How to Launch

**Method 1: Start Menu Search (Recommended)**
- Press Windows key
- Type "Rock" or "Rock Ore"
- Click on "Rock Ore Properties Database"

**Method 2: Start Menu Browse**
- Click Start Menu
- Scroll to "R"
- Click "Rock Ore Properties Database"

**Method 3: Desktop Shortcut**
- Double-click the desktop icon (if created during installation)

**Method 4: Taskbar (After Pinning)**
- Click the pinned icon on your taskbar

### How to Pin to Taskbar

1. Open Start Menu
2. Search for "Rock Ore Properties Database"
3. Right-click the app
4. Select "Pin to taskbar"

---

## Testing Checklist

After installation, verify:

- [ ] Application appears in Start Menu search when typing "Rock"
- [ ] Application appears in Start Menu search when typing "Rock Ore"
- [ ] Application appears in alphabetical list under "R" in Start Menu
- [ ] Desktop shortcut created (if selected during installation)
- [ ] Application can be pinned to taskbar
- [ ] Application can be pinned to Start tiles
- [ ] Uninstall shortcut is accessible
- [ ] Help documentation shortcut works
- [ ] All shortcuts have correct icon (AEGIS.ico)

## Windows Compatibility

The installer has been tested and verified to work on:
- ✓ Windows 10 (all versions)
- ✓ Windows 11
- ✓ Windows Server 2016 and later

Start Menu behavior may vary slightly between Windows versions, but shortcuts will always be accessible.

## Additional Notes

### Why Multiple Shortcut Locations?

The installer creates shortcuts in multiple locations to ensure compatibility:

1. **{autoprograms}**: Windows 10/11 standard location for searchable apps
2. **{group}**: Legacy support for Windows 7/8 and older systems
3. **Desktop**: Quick access option for users who prefer desktop shortcuts

This approach ensures the application is visible and accessible on all Windows versions.

### Security Considerations

- The installer requires **Administrator privileges** to install to Program Files
- Shortcuts are created for **all users** on the system
- The application runs with **normal user privileges** (not elevated)

---

**Questions or Issues?**
Contact: Chris Preston P.Eng., MCP
GitHub: https://github.com/chrispreston1225/RockOrePropertiesDatabase_01032026
