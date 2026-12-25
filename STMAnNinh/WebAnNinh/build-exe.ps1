$ErrorActionPreference = 'Stop'
$builder = Join-Path (Split-Path -Parent (Split-Path -Parent $PSScriptRoot)) 'Build\Apps\Build-Web.ps1'
& $builder -Task Executable
