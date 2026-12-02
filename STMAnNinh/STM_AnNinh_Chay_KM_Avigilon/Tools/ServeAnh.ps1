# Mở thư mục ảnh cảnh báo qua HTTP (mặc định cổng 85, chỉ đọc) để xem ảnh bằng trình duyệt / link trong tin nhắn.
# Chạy:  powershell -ExecutionPolicy Bypass -File Tools\ServeAnh.ps1 -Folder "D:\DuLieuAnh"
# Truy cập: http://<IP máy>:85/<đường dẫn tương đối của ảnh trong thư mục>   (vd http://192.168.1.10:85/2026_Thang_12/01_12_2026/Cam1/abc.jpg)
# Cần chạy bằng quyền Administrator. Hoặc chạy MỘT LẦN (Administrator) lệnh sau rồi chạy script bằng user thường:
#   netsh http add urlacl url=http://+:85/ user=Everyone
# Chỉ phục vụ file ảnh/video (jpg, jpeg, png, bmp, mp4); không liệt kê thư mục; chặn truy cập ra ngoài thư mục gốc.
param(
    [Parameter(Mandatory = $true)][string]$Folder,
    [int]$Port = 85,
    [string]$Bind = "+"   # "+" = mọi địa chỉ (cần Administrator); "localhost" = chỉ máy này (không cần quyền)
)

$ErrorActionPreference = "Stop"
$root = [System.IO.Path]::GetFullPath($Folder)
if (-not (Test-Path -LiteralPath $root -PathType Container)) { throw "Không thấy thư mục: $root" }
if (-not $root.EndsWith("\")) { $root += "\" }

$types = @{ ".jpg" = "image/jpeg"; ".jpeg" = "image/jpeg"; ".png" = "image/png"; ".bmp" = "image/bmp"; ".mp4" = "video/mp4" }

$listener = New-Object System.Net.HttpListener
try {
    $listener.Prefixes.Add("http://${Bind}:$Port/")
    $listener.Start()
}
catch {
    throw "Không mở được cổng $Port ($($_.Exception.Message)). Chạy bằng quyền Administrator, hoặc cổng đang bị chương trình khác dùng (kiểm tra: netstat -ano | findstr :$Port)."
}
Write-Host "Đang phục vụ '$root' trên cổng $Port (mọi địa chỉ của máy). Nhấn Ctrl+C để dừng."

try {
    while ($listener.IsListening) {
        $ctx = $listener.GetContext()
        $res = $ctx.Response
        try {
            $rel = [System.Uri]::UnescapeDataString($ctx.Request.Url.AbsolutePath.TrimStart("/")).Replace("/", "\")
            $full = [System.IO.Path]::GetFullPath((Join-Path $root $rel))
            $ext = [System.IO.Path]::GetExtension($full).ToLowerInvariant()
            if (-not $full.StartsWith($root, [System.StringComparison]::OrdinalIgnoreCase) -or -not $types.ContainsKey($ext) -or -not (Test-Path -LiteralPath $full -PathType Leaf)) {
                $res.StatusCode = 404
            }
            else {
                $bytes = [System.IO.File]::ReadAllBytes($full)
                $res.ContentType = $types[$ext]
                $res.ContentLength64 = $bytes.Length
                $res.OutputStream.Write($bytes, 0, $bytes.Length)
            }
        }
        catch { $res.StatusCode = 500 }
        finally { $res.Close() }
    }
}
finally { $listener.Stop() }
