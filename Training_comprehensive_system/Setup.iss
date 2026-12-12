[Setup]
AppName=Training Comprehensive System (TCS)
AppVersion=1.0
AppPublisher=Your Company
AppPublisherURL=https://example.com
DefaultDirName={autopf}\TCS
DefaultGroupName=TCS
OutputDir=Output
OutputBaseFilename=TCS_Installer
Compression=lzma
SolidCompression=yes
ArchitecturesAllowed=x86 x64
ArchitecturesInstallIn64BitMode=x64
WizardStyle=modern
SetupIconFile=src\CCS.App\icon.ico
UninstallDisplayIcon={app}\CCS.App.exe

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "PublishFolder\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "ndp48-x86-x64-allos-enu.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall

[Icons]
Name: "{group}\TCS"; Filename: "{app}\CCS.App.exe"
Name: "{autodesktop}\TCS"; Filename: "{app}\CCS.App.exe"; Tasks: desktopicon

[Run]
Filename: "{tmp}\ndp48-x86-x64-allos-enu.exe"; Parameters: "/q /norestart"; StatusMsg: "Installing .NET Framework 4.8..."; Check: NeedsNet48
Filename: "{app}\CCS.App.exe"; Description: "{cm:LaunchProgram,TCS}"; Flags: nowait postinstall skipifsilent

[Code]
function NeedsNet48: Boolean;
var
  Version: String;
begin
  Result := True;
  if RegQueryStringValue(HKLM, 'SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full', 'Release', Version) then
  begin
    if StrToIntDef(Version, 0) >= 528040 then
      Result := False;
  end;
end;

function InitializeSetup: Boolean;
begin
  Result := True;
  if not FileExists('ndp48-x86-x64-allos-enu.exe') and NeedsNet48 then
  begin
    MsgBox('The .NET Framework 4.8 installer (ndp48-x86-x64-allos-enu.exe) was not found next to this setup file.', mbError, MB_OK);
    Result := False;
  end;
end;