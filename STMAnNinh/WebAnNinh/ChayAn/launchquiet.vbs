Set WshShell = CreateObject("WScript.Shell")
ThuMuc = CreateObject("Scripting.FileSystemObject").GetParentFolderName(WScript.ScriptFullName)
WshShell.Run Chr(34) & ThuMuc & "\launchquiet.bat" & Chr(34), 0
Set WshShell = Nothing
