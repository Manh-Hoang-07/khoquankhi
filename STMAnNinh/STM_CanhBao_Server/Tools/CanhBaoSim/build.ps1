# Biên dịch CanhBaoSim.exe (cần .NET Framework 4.x, không cần cài thêm gì). Chạy: powershell -File Tools\CanhBaoSim\build.ps1
$here = $PSScriptRoot
$mqtt = Join-Path $here '..\..\packages\MQTTnet.3.1.2\lib\net461\MQTTnet.dll'
$csc  = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$out  = Join-Path $here 'bin'
New-Item -ItemType Directory -Force $out | Out-Null
Copy-Item $mqtt $out -Force
& $csc /nologo /target:exe "/out:$out\CanhBaoSim.exe" "/reference:$out\MQTTnet.dll" (Join-Path $here 'CanhBaoSim.cs')
if ($LASTEXITCODE -ne 0) { throw "Biên dịch lỗi" }
Write-Host "Xong: $out\CanhBaoSim.exe"
