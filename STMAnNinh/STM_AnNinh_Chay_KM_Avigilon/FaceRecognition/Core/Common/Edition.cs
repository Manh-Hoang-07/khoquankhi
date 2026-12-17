using System;
using System.IO;

namespace STM_AnNinh.Core.Common
{
    /// <summary>
    /// Bản build của phần mềm. Chọn bằng symbol build: EDITION_PLATE (biển số), EDITION_FIRESMOKE (khói cháy);
    /// không có symbol nào = bản gộp (đường dẫn và mặc định như trước đây).
    /// Build: msbuild /p:Edition=Plate hoặc /p:Edition=FireSmoke.
    /// </summary>
    public static class Edition
    {
#if EDITION_PLATE
        public const string Code = "Plate";
        public const string Folder = "CMS-AIS_PlateRecognition";
        public const string SystemName = "Core phần mềm nhận diện biển số xe ô tô";
        public const bool HasPlate = true;
        public const bool HasFireSmoke = false;
#elif EDITION_FIRESMOKE
        public const string Code = "FireSmoke";
        public const string Folder = "CMS-AIS_FireSmokeDetection";
        public const string SystemName = "Core phần mềm phát hiện cảnh báo cháy, khói";
        public const bool HasPlate = false;
        public const bool HasFireSmoke = true;
#else
        public const string Code = "";
        public const string Folder = "CMS-AIS_Processing";
        public const string SystemName = "CMS-AIS";
        public const bool HasPlate = true;
        public const bool HasFireSmoke = true;
#endif

        public static bool IsSplit { get { return Code.Length > 0; } }

        /// <summary>
        /// Tên định danh của tiến trình: dùng cho mutex chống chạy trùng và khóa khởi động cùng Windows.
        /// Mỗi bản một tên khác nhau để 2 bản chạy được cùng lúc trên một máy (bản gộp: giữ nguyên ProductName như cũ).
        /// </summary>
        public static string InstanceName
        {
            get { return System.Windows.Forms.Application.ProductName + (IsSplit ? "_" + Code : ""); }
        }

        /// <summary>Thư mục cấu hình của máy: %ProgramData%\Silver Sea Software\&lt;tên thư mục cài&gt;.</summary>
        public static string ConfigDir
        {
            get { return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Silver Sea Software", Folder); }
        }

        /// <summary>Thư mục cấu hình của chính bản này trước khi chuẩn hóa tên, tính từ ProgramData.</summary>
        public static string PreviousDir
        {
            get { return IsSplit ? @"Silver Sea Software\CMS_AIS_AnNinh_" + Code : @"STM\STM_AnNinh_KM"; }
        }
    }
}
