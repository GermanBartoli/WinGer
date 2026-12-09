[Setup]
AppId=GermanBartoli.WinGer
AppName=WinGer
AppVersion={#VersionApp}
DefaultDirName={localappdata}\Programs\WinGer
DisableDirPage=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
CloseApplications=force
CloseApplicationsFilter=WinGer.exe
MinVersion=10.0.17763
OutputBaseFilename=WinGer-Setup
SetupIconFile=..\src\WinGer\Assets\WinGer.ico
UninstallDisplayIcon={app}\WinGer.exe
AppPublisher=German Bartoli
WizardStyle=modern
DisableWelcomePage=no
ArchitecturesAllowed=x64os
ArchitecturesInstallIn64BitMode=x64os
ShowLanguageDialog=no
[Languages]
Name: "es"; MessagesFile: "compiler:Languages\Spanish.isl"

[Files]
#include ListaArchivos

[Icons]
Name: "{userprograms}\WinGer"; Filename: "{app}\WinGer.exe"

[Code]
procedure CurPageChanged(CurPageID: Integer);
begin
  if (CurPageID = wpReady) and FileExists(ExpandConstant('{app}\WinGer.exe')) then
  begin
    WizardForm.ReadyLabel.Caption := 'WinGer ya está instalado. Si está abierto, el asistente te ofrecerá cerrarlo para actualizar. Terminá primero las operaciones en curso.';
    WizardForm.NextButton.Caption := '&Actualizar';
  end;
end;
