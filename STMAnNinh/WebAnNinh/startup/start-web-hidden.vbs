' Run the web in the background, without a console window:
' CMS-AIS_Web.exe when it is there (deployed build), otherwise "node app.js" (running from source).
Set shell = CreateObject("WScript.Shell")
Set fso = CreateObject("Scripting.FileSystemObject")
' the web root is the parent of this script's folder (the .exe or app.js, .env, ssl live there)
root = fso.GetParentFolderName(fso.GetParentFolderName(WScript.ScriptFullName))
shell.CurrentDirectory = root
exe = fso.BuildPath(root, "CMS-AIS_Web.exe")
If fso.FileExists(exe) Then
    shell.Run """" & exe & """", 0, False
Else
    shell.Run "node app.js", 0, False
End If
