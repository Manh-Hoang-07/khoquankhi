' Run the web (node app.js) in the background, without a console window.
Set shell = CreateObject("WScript.Shell")
Set fso = CreateObject("Scripting.FileSystemObject")
' the web root is the parent of this script's folder (app.js, .env, ssl live there)
shell.CurrentDirectory = fso.GetParentFolderName(fso.GetParentFolderName(WScript.ScriptFullName))
shell.Run "node app.js", 0, False
