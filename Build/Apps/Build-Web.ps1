param(
    [Parameter(Mandatory = $true)][ValidateSet('Executable', 'Installer', 'Update')][string]$Task,
    [string]$MSBuild = 'C:\Program Files\Microsoft Visual Studio\18\Insiders\MSBuild\Current\Bin\MSBuild.exe',
    [string]$Dist = 'D:\BienBac\Softwares\Khoqk',
    [switch]$NoProtect
)
$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
. (Join-Path (Split-Path -Parent $PSScriptRoot) 'Helpers\Build-Common.ps1')
$appDir = Resolve-AppDirectory $repositoryRoot 'WebAnNinh'
$output = Join-Path $appDir 'dist\CMS-AIS_Web'

function Invoke-WebExecutableBuild {
    Push-Location $appDir
    try {
        New-Item -ItemType Directory -Force $output, "$output\ssl", "$output\key", "$output\configFile", "$output\startup" | Out-Null
        if (-not (Test-Path -LiteralPath 'node_modules')) {
            & npm ci | Out-Host
            if ($LASTEXITCODE -ne 0) { throw 'npm ci lỗi.' }
        }
        & npx --yes '@yao-pkg/pkg@6.26.3' . --targets node22-win-x64 --compress GZip --output "$output\CMS-AIS_Web.exe" | Out-Host
        if ($LASTEXITCODE -ne 0) { throw 'Build exe Web lỗi.' }

        Copy-Item -LiteralPath 'startup\start-web-hidden.vbs' -Destination "$output\startup\" -Force
        Copy-Item -LiteralPath 'configFile\features.example.json' -Destination "$output\configFile\" -Force
        Copy-Item -LiteralPath '.env.example' -Destination "$output\" -Force
        foreach ($file in @('ssl\cert.crt', 'ssl\private.key')) {
            if (-not (Test-Path -LiteralPath (Join-Path $output $file)) -and (Test-Path -LiteralPath $file)) {
                Copy-Item -LiteralPath $file -Destination (Join-Path $output $file)
            }
        }
    }
    finally {
        Pop-Location
    }
}

function New-WebInstallerArchive {
    $stage = Join-Path $env:TEMP ("cms-web-package-" + [guid]::NewGuid().ToString('N'))
    $root = Join-Path $stage 'CMS-AIS_Web'
    try {
        New-Item -ItemType Directory -Force "$root\startup", "$root\configFile", "$root\ssl", "$root\key" | Out-Null
        Copy-Item -LiteralPath "$output\CMS-AIS_Web.exe", "$output\.env.example" -Destination $root
        Copy-Item -LiteralPath "$output\startup\start-web-hidden.vbs" -Destination "$root\startup"
        Copy-Item -LiteralPath "$output\configFile\features.example.json" -Destination "$root\configFile"
        Copy-Item -LiteralPath "$appDir\ssl\cert.crt", "$appDir\ssl\private.key" -Destination "$root\ssl"
        $masterKey = Join-Path $repositoryRoot 'STMAnNinh\STM_AnNinh_Chay_KM_Avigilon\Installer\key\master.key'
        Copy-Item -LiteralPath $masterKey -Destination "$root\key"
        return (New-BuildArchive $root $Dist 'CMS-AIS_Web')
    }
    finally {
        if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
    }
}

function New-WebUpdateArchive {
    $stage = Join-Path $env:TEMP ("cms-web-update-" + [guid]::NewGuid().ToString('N'))
    $root = Join-Path $stage 'CMS-AIS_Web'
    try {
        New-Item -ItemType Directory -Force (Join-Path $root 'startup') | Out-Null
        Copy-Item -LiteralPath "$output\CMS-AIS_Web.exe" -Destination $root
        Copy-Item -LiteralPath "$output\startup\start-web-hidden.vbs" -Destination (Join-Path $root 'startup')
        return (New-BuildArchive $root $Dist "CMS-AIS_Web_Update_$(Get-Date -Format yyyyMMdd)")
    }
    finally {
        if (Test-Path -LiteralPath $stage) { Remove-Item -LiteralPath $stage -Recurse -Force }
    }
}

if ($Task -eq 'Executable') {
    Invoke-WebExecutableBuild
}
else {
    Invoke-WebExecutableBuild
    if ($Task -eq 'Installer') {
        New-WebInstallerArchive
    }
    else {
        New-WebUpdateArchive
    }
}
