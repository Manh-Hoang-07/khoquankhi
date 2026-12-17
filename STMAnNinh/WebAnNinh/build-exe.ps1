# Build web thanh dist\CMS-AIS_Web\ : CMS-AIS_Web.exe + cac file de canh no. Chep ca thu muc do len may chu.
# Build lai chi thay .exe va script khoi dong; .env, key\, ssl\ da co trong dist thi giu nguyen.
$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot
$out = Join-Path $PSScriptRoot 'dist\CMS-AIS_Web'
New-Item -ItemType Directory -Force $out, "$out\ssl", "$out\key", "$out\configFile", "$out\startup" | Out-Null

if (-not (Test-Path node_modules)) {
    npm ci
    if ($LASTEXITCODE -ne 0) { throw 'npm ci loi' }
}
npx --yes '@yao-pkg/pkg@6.26.3' . --targets node22-win-x64 --compress GZip --output "$out\CMS-AIS_Web.exe"
if ($LASTEXITCODE -ne 0) { throw 'pkg build loi' }

Copy-Item startup\start-web-hidden.vbs "$out\startup\" -Force
Copy-Item configFile\features.example.json "$out\configFile\" -Force
Copy-Item .env.example "$out\" -Force
foreach ($f in 'ssl\cert.crt', 'ssl\private.key') {
    if (-not (Test-Path "$out\$f") -and (Test-Path $f)) { Copy-Item $f "$out\$f" }
}
Write-Host "Xong: $out"
