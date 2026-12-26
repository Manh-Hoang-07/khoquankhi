using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;

namespace STM_AnNinh.Core.Maps
{
    /// <summary>
    /// Khởi động sẵn trình duyệt nhúng của bản đồ offline. Lần đầu trong phiên, Chromium mất khoảng 5 giây để khởi động;
    /// làm trước lúc mở app thì lần đầu người dùng xem bản đồ chỉ còn khoảng nửa giây.
    /// </summary>
    public static class MapWarmup
    {
        static Form holder;
        static bool initializeTried;

        /// <summary>
        /// Khởi tạo Chromium với thư mục dữ liệu riêng cho phần mềm này, gọi trước khi tạo trình duyệt nhúng đầu tiên.
        /// Chromium khóa thư mục dữ liệu: để mặc định thì hai phần mềm mở cùng lúc sẽ giành nhau, một bên không hiện bản đồ.
        /// Trả về false nếu Chromium không dùng được. CEF chỉ cho khởi tạo một lần mỗi tiến trình nên đã hỏng thì không thử lại.
        /// </summary>
        public static bool InitializeCef()
        {
            if (Cef.IsInitialized == true) return true;
            if (initializeTried) return false;
            initializeTried = true;
            var settings = new CefSettings
            {
                RootCachePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "CMS-AIS", "Chromium", Path.GetFileNameWithoutExtension(Application.ExecutablePath)
                        + (Edition.IsSplit ? "_" + Edition.Code : "")) // bản biển số và khói cháy cùng tên exe
            };
            // phần mềm chạy bằng quyền quản trị: không có cờ này Chromium tự mở lại phần mềm ở quyền thường và không khởi tạo
            settings.CefCommandLineArgs.Add("do-not-de-elevate");
            try
            {
                if (Cef.Initialize(settings)) return true;
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi tạo được Chromium cho bản đồ",
                    data: new { cache = settings.RootCachePath });
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi tạo được Chromium cho bản đồ", ex);
            }
            return false;
        }

        public static void Start(Form owner)
        {
            if (holder != null || !MapView.UseOffline) return;
            string url = MapWebPage.Url(AppState.configs.mapServerUrl);
            if (url == "") return;
            try
            {
                // trình duyệt chỉ chạy khi control đã được tạo thật: đặt trong một cửa sổ nằm ngoài màn hình
                if (!InitializeCef()) return;
                holder = new OffscreenForm { Owner = owner };
                holder.Controls.Add(new ChromiumWebBrowser(url) { Dock = DockStyle.Fill });
                holder.Show();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không khởi động sẵn được bản đồ", ex);
            }
        }

        class OffscreenForm : Form
        {
            public OffscreenForm()
            {
                FormBorderStyle = FormBorderStyle.None;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;
                Bounds = new Rectangle(-32000, -32000, 300, 200);
            }

            protected override bool ShowWithoutActivation { get { return true; } }

            protected override CreateParams CreateParams
            {
                get
                {
                    var p = base.CreateParams;
                    p.ExStyle |= 0x08000080; // WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW: không lấy tiêu điểm, không hiện trong Alt+Tab
                    return p;
                }
            }
        }
    }
}
