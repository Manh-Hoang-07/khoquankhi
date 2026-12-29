# Shared build/package primitives used by the individual app handlers.
$ErrorActionPreference = 'Stop'

function Resolve-AppDirectory([string]$RepositoryRoot, [string]$DirectoryPattern) {
    $sourceRoot = Join-Path $RepositoryRoot 'STMAnNinh'
    $resolvedPaths = @(Resolve-Path -Path (Join-Path $sourceRoot $DirectoryPattern) -ErrorAction Stop)
    if ($resolvedPaths.Count -ne 1) {
        throw "Mong đợi một thư mục app khớp '$DirectoryPattern', tìm thấy $($resolvedPaths.Count)."
    }
    return $resolvedPaths[0].Path
}

function New-BuildArchive([string]$SourceDirectory, [string]$DestinationDirectory, [string]$BaseName) {
    New-Item -ItemType Directory -Force $DestinationDirectory | Out-Null
    $rar = Join-Path $env:ProgramFiles 'WinRAR\Rar.exe'
    if (Test-Path -LiteralPath $rar) {
        $file = Join-Path $DestinationDirectory "$BaseName.rar"
        if (Test-Path -LiteralPath $file) { Remove-Item -LiteralPath $file -Force }
        & $rar a -r -ep1 -idq $file $SourceDirectory | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "WinRAR không tạo được file: $file" }
    }
    else {
        $file = Join-Path $DestinationDirectory "$BaseName.zip"
        Compress-Archive -LiteralPath $SourceDirectory -DestinationPath $file -Force
    }
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) {
        throw "Không tạo được file nén: $file"
    }
    return $file
}

function Invoke-AppInstallerBuild($Definition, [string]$RepositoryRoot, [string]$MSBuild, [string]$Dist, [switch]$NoProtect) {
    $appDir = Resolve-AppDirectory $RepositoryRoot $Definition.Directory
    $installerDir = Join-Path $appDir 'Installer'
    $startedAt = Get-Date

    if ($Definition.Kind -eq 'Avigilon') {
        $builder = Join-Path $installerDir 'build_all.ps1'
        if (-not (Test-Path -LiteralPath $builder)) { throw "Không tìm thấy script build bộ cài: $builder" }
        & $builder -Edition $Definition.Edition -MSBuild $MSBuild -NoProtect:$NoProtect | Out-Host
    }
    else {
        $project = Join-Path $appDir $Definition.Project
        if (-not (Test-Path -LiteralPath $project)) { throw "Không tìm thấy project: $project" }
        if ($Definition.Net10) {
            $dotnet = Join-Path $env:LOCALAPPDATA 'Codex\dotnet10\dotnet.exe'
            if (-not (Test-Path -LiteralPath $dotnet)) { $dotnet = 'dotnet' }
            & $dotnet build $project -c Release "-p:Platform=$($Definition.Platform)" | Out-Host
            if ($LASTEXITCODE -ne 0) { throw "dotnet build lỗi với $($Definition.Name)." }
        }
        else {
            if (-not (Test-Path -LiteralPath $MSBuild)) { throw "Không tìm thấy MSBuild: $MSBuild" }
            & $MSBuild $project -restore:false -nologo -v:m -p:Configuration=Release "-p:Platform=$($Definition.Platform)" | Out-Host
            if ($LASTEXITCODE -ne 0) { throw "MSBuild lỗi với $($Definition.Name)." }
        }

        $builder = Join-Path $installerDir 'Build-Package.ps1'
        if (-not (Test-Path -LiteralPath $builder)) { throw "Không tìm thấy script đóng gói: $builder" }
        & $builder -App $Definition.PackageApp -NoProtect:$NoProtect | Out-Host
    }
    if ($LASTEXITCODE -ne 0) { throw "Build bộ cài lỗi với $($Definition.Name)." }

    $outputDirectory = Join-Path $installerDir 'Output'
    $setup = Get-ChildItem -LiteralPath $outputDirectory -File -Filter '*.exe' -ErrorAction SilentlyContinue |
        Where-Object { $_.LastWriteTime -ge $startedAt } |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
    if (-not $setup) { throw "Không tìm thấy bộ cài mới của $($Definition.Name)." }

    New-Item -ItemType Directory -Force $Dist | Out-Null
    $destination = Join-Path $Dist $setup.Name
    Copy-Item -LiteralPath $setup.FullName -Destination $destination -Force
    return $destination
}

function Update-AboutBuildMetadata([string]$AboutPath, [string]$ExePath) {
    $versionInfo = [Diagnostics.FileVersionInfo]::GetVersionInfo($ExePath)
    $version = $versionInfo.ProductVersion
    if ([string]::IsNullOrWhiteSpace($version)) { $version = $versionInfo.FileVersion }
    if ([string]::IsNullOrWhiteSpace($version)) { throw "Không lấy được version từ $ExePath" }

    $buildDate = (Get-Item -LiteralPath $ExePath).LastWriteTime.ToString('dd/MM/yyyy')
    $lines = @(Get-Content -LiteralPath $AboutPath -Encoding UTF8)
    $hasBuildDate = $false
    $hasVersion = $false
    for ($i = 0; $i -lt $lines.Count; $i++) {
        if ($lines[$i] -match '^\s*#?\s*build_date=') {
            $lines[$i] = "build_date=$buildDate"
            $hasBuildDate = $true
        }
        elseif ($lines[$i] -match '^\s*#?\s*version=') {
            $lines[$i] = "version=$version"
            $hasVersion = $true
        }
    }
    if (-not $hasBuildDate) { $lines += "build_date=$buildDate" }
    if (-not $hasVersion) { $lines += "version=$version" }
    Set-Content -LiteralPath $AboutPath -Value $lines -Encoding UTF8
}

function Invoke-ProcessingUpdateBuild($Definition, [string]$RepositoryRoot, [string]$Dist) {
    $appDir = Resolve-AppDirectory $RepositoryRoot $Definition.Directory
    $run = [Guid]::NewGuid().ToString('N')
    $publish = Join-Path $appDir "FaceRecognition\bin\update-net10\$run"
    & (Join-Path $appDir 'Installer\Publish-Net10.ps1') -Edition $Definition.Edition -OutputDirectory $publish
    $protected = Join-Path $appDir "Installer\ProtectedUpdate_$run\CMS-AIS.dll"
    & (Join-Path $appDir 'Installer\Protect-Exe.ps1') -Source (Join-Path $publish 'CMS-AIS.dll') -Target $protected
    Copy-Item -LiteralPath $protected -Destination (Join-Path $publish 'CMS-AIS.dll') -Force
    $target = Join-Path $Dist $Definition.UpdateFolder
    New-Item -ItemType Directory -Force $target | Out-Null
    foreach ($file in Get-ChildItem -LiteralPath $publish -File -Recurse) {
        if ($file.Name -like 'SilverSea*') { continue }
        $relative = $file.FullName.Substring($publish.Length).TrimStart('\')
        $destination = Join-Path $target $relative
        New-Item -ItemType Directory -Force (Split-Path -Parent $destination) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $destination -Force
    }
    return $target
}

function Invoke-AppUpdateBuild($Definition, [string]$RepositoryRoot, [string]$MSBuild, [string]$Dist) {
    if ($Definition.Kind -eq 'Avigilon' -and $Definition.Directory -eq 'Processing') {
        return Invoke-ProcessingUpdateBuild $Definition $RepositoryRoot $Dist
    }
    $appDir = Resolve-AppDirectory $RepositoryRoot $Definition.Directory
    $installerDir = Join-Path $appDir 'Installer'
    $targetDirectory = Join-Path $Dist $Definition.UpdateFolder
    $target = Join-Path $targetDirectory $Definition.Exe

    if (Test-Path -LiteralPath $target) { Remove-Item -LiteralPath $target -Force }

    $projectPath = Join-Path $appDir $Definition.Project
    $packages = Join-Path (Split-Path -Parent $projectPath) 'packages.config'
    $setup = Get-ChildItem -LiteralPath (Join-Path $installerDir 'Output') -File -Filter '*.exe' -ErrorAction SilentlyContinue |
        Sort-Object LastWriteTime -Descending |
        Select-Object -First 1
    if ($setup -and (Test-Path -LiteralPath $packages) -and (Get-Item -LiteralPath $packages).LastWriteTime -gt $setup.LastWriteTime) {
        Write-Warning "packages.config đã đổi sau bộ cài gần nhất: nên phát hành bằng bộ cài đầy đủ."
    }

    $outputDirectory = Join-Path $appDir $Definition.UpdateOutput
    if ($Definition.Net10) {
        $dotnet = Join-Path $env:LOCALAPPDATA 'Codex\dotnet10\dotnet.exe'
        if (-not (Test-Path -LiteralPath $dotnet)) { $dotnet = 'dotnet' }
        $buildArgs = @('build', $projectPath, '-c', 'Release', "-p:Platform=$($Definition.Platform)")
        & $dotnet @buildArgs | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "dotnet build lỗi với $($Definition.Name)." }
    }
    else {
        if (-not (Test-Path -LiteralPath $MSBuild)) { throw "Không tìm thấy MSBuild: $MSBuild" }
        $buildArgs = @($projectPath, '-restore:false', '-nologo', '-v:m', '-p:Configuration=Release', "-p:Platform=$($Definition.Platform)")
        if ($Definition.Edition) {
            $buildArgs += "-p:Edition=$($Definition.Edition)", "-p:OutputPath=$outputDirectory\"
        }
        & $MSBuild @buildArgs | Out-Host
        if ($LASTEXITCODE -ne 0) { throw "MSBuild lỗi với $($Definition.Name)." }
    }

    if ($Definition.Edition) {
        $releaseDirectory = Join-Path $appDir 'FaceRecognition\bin\x64\Release'
        & robocopy $releaseDirectory $outputDirectory 'SilverSea*.dll' /E /XC /XN /XO /NFL /NDL /NJH /NJS /NP | Out-Null
        if ($LASTEXITCODE -ge 8) { throw "Không sao chép được DLL SilverSea cho $($Definition.Name)." }
        $global:LASTEXITCODE = 0
    }

    $sourceExe = Join-Path $outputDirectory $Definition.Exe
    if (-not (Test-Path -LiteralPath $sourceExe -PathType Leaf)) { throw "Không tìm thấy exe sau khi build: $sourceExe" }
    $protectedExe = Join-Path $installerDir "$($Definition.ProtectedFolder)\$($Definition.Exe)"
    $protector = Join-Path $installerDir 'Protect-Exe.ps1'
    & $protector -Source $sourceExe -Target $protectedExe | Out-Host
    if (-not (Test-Path -LiteralPath $protectedExe -PathType Leaf)) { throw "Không tìm thấy exe đã bảo vệ: $protectedExe" }

    New-Item -ItemType Directory -Force $targetDirectory | Out-Null
    Copy-Item -LiteralPath $protectedExe -Destination $target
    $aboutPath = Join-Path $targetDirectory 'about.txt'
    if ($Definition.AboutSource) {
        Copy-Item -LiteralPath (Join-Path $appDir $Definition.AboutSource) -Destination $aboutPath -Force
    }
    elseif ($Definition.About) {
        Set-Content -LiteralPath $aboutPath -Value $Definition.About -Encoding UTF8
    }
    if ($Definition.AboutSource -or $Definition.About) {
        Update-AboutBuildMetadata -AboutPath $aboutPath -ExePath $sourceExe
    }

    if ($Definition.Edition) { Remove-Item -LiteralPath $outputDirectory -Recurse -Force }
    return $target
}
