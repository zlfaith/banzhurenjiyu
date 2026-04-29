; Unicode Inno Setup Script
[Setup]
AppName=班主任寄语与倒计时
AppVersion=1.0
AppPublisher=班主任寄语与倒计时
DefaultDirName={pf}\班主任寄语与倒计时
DefaultGroupName=班主任寄语与倒计时
OutputBaseFilename=班主任寄语与倒计时_Setup
Compression=lzma
SolidCompression=yes
WizardStyle=modern

; [Languages]
; Name: "chinesesimplified"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"

[Files]
Source: "bin\Release\net6.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{group}\班主任寄语与倒计时"; Filename: "{app}\DesktopMessageApp.exe"
Name: "{commondesktop}\班主任寄语与倒计时"; Filename: "{app}\DesktopMessageApp.exe"; Tasks: desktopicon

[Tasks]
Name: "desktopicon"; Description: "创建桌面快捷方式"; GroupDescription: "其他任务:"; Flags: checkedonce

[Run]
Filename: "{app}\DesktopMessageApp.exe"; Description: "启动程序"; Flags: postinstall nowait