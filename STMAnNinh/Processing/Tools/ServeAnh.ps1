# Mở thư mục ảnh cảnh báo qua HTTP (mặc định cổng 85, chỉ đọc) để xem ảnh bằng trình duyệt / link trong tin nhắn.
# Chạy:  powershell -ExecutionPolicy Bypass -File Tools\ServeAnh.ps1 -Folder "D:\DuLieuAnh"
# Máy lưu ảnh ở nhiều ổ (Tùy chọn > Lưu trữ): ghi tất cả thư mục, cách nhau bởi dấu ;  -Folder "D:\DuLieuAnh;E:\DuLieuAnh"
# Ảnh được tìm lần lượt trong từng thư mục theo thứ tự ghi. Ổ đang không có thì bỏ qua.
# Truy cập: http://<IP máy>:85/<đường dẫn tương đối của ảnh trong thư mục>   (vd http://192.168.1.10:85/2026_Thang_12/01_12_2026/Cam1/abc.jpg)
# Cần chạy bằng quyền Administrator. Hoặc chạy MỘT LẦN (Administrator) lệnh sau rồi chạy script bằng user thường:
#   netsh http add urlacl url=http://+:85/ user=Everyone
# Chỉ phục vụ file ảnh/video (jpg, jpeg, png, bmp, mp4); không liệt kê thư mục; chặn truy cập ra ngoài thư mục gốc.
param(
    [Parameter(Mandatory = $true)][string[]]$Folder,
    [int]$Port = 85,
    [string]$Bind = "+"   # "+" = mọi địa chỉ (cần Administrator); "localhost" = chỉ máy này (không cần quyền)
)

$ErrorActionPreference = "Stop"
$roots = @($Folder -split ';' | ForEach-Object { $_.Trim() } | Where-Object { $_ } | ForEach-Object {
    [System.IO.Path]::GetFullPath($_).TrimEnd('\') + "\"
})
if (-not ($roots | Where-Object { Test-Path -LiteralPath $_ -PathType Container })) { throw "Không thấy thư mục nào trong: $($roots -join '; ')" }

$types = @{ ".jpg" = "image/jpeg"; ".jpeg" = "image/jpeg"; ".png" = "image/png"; ".bmp" = "image/bmp"; ".mp4" = "video/mp4" }

$listener = New-Object System.Net.HttpListener
try {
    $listener.Prefixes.Add("http://${Bind}:$Port/")
    $listener.Start()
}
catch {
    throw "Không mở được cổng $Port ($($_.Exception.Message)). Chạy bằng quyền Administrator, hoặc cổng đang bị chương trình khác dùng (kiểm tra: netstat -ano | findstr :$Port)."
}
Write-Host "Đang phục vụ '$($roots -join "', '")' trên cổng $Port (mọi địa chỉ của máy). Nhấn Ctrl+C để dừng."

try {
    while ($listener.IsListening) {
        $ctx = $listener.GetContext()
        $res = $ctx.Response
        try {
            $rel = [System.Uri]::UnescapeDataString($ctx.Request.Url.AbsolutePath.TrimStart("/")).Replace("/", "\")
            $full = $null
            foreach ($root in $roots) {
                $candidate = [System.IO.Path]::GetFullPath($root + $rel)
                if ($candidate.StartsWith($root, [System.StringComparison]::OrdinalIgnoreCase) -and [System.IO.File]::Exists($candidate)) { $full = $candidate; break }
            }
            $ext = if ($full) { [System.IO.Path]::GetExtension($full).ToLowerInvariant() } else { "" }
            if (-not $full -or -not $types.ContainsKey($ext)) {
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
