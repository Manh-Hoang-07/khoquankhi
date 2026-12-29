using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;
using GMap.NET;
using GMap.NET.Geometry;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Maps;

namespace STM_AnNinh.Controls.Maps
{
    /// <summary>
    /// Khung bản đồ dùng chung: hiện trang bản đồ của máy chủ trong mạng LAN (cùng giao diện ở mọi chỗ).
    /// Che bằng dòng "Đang tải bản đồ" cho đến khi bản đồ vẽ xong tại điểm cần xem.
    /// </summary>
    public partial class WebMapView : UserControl
    {
        PointLatLng point;
        int zoom;
        bool pin, hasTarget, loading, ready;
        ChromiumWebBrowser browser; // null nếu Chromium không khởi tạo được
        string trackScript; // khác null: đang xem hành trình thay vì một điểm

        /// <summary>Ô nhỏ: ẩn các nút trên bản đồ.</summary>
        [DefaultValue(false)]
        public bool Compact { get; set; }

        /// <summary>Cho bấm chuột phải lên bản đồ để chọn điểm.</summary>
        [DefaultValue(false)]
        public bool Pickable { get; set; }

        /// <summary>Đã chọn điểm bằng chuột phải.</summary>
        public event Action<PointLatLng> PointPicked;

        /// <summary>Bấm Esc khi đang thao tác trên bản đồ.</summary>
        public event Action CloseRequested;

        /// <summary>Bấm đúp vào một điểm của hành trình (tham số: TrackPoint.index).</summary>
        public event Action<int> MarkerOpened;

        bool browserFailed; // Chromium không khởi tạo được: không thử lại, không khóa luồng giao diện

        public WebMapView()
        {
            InitializeComponent();
            // Không tạo ChromiumWebBrowser ở đây: tạo trình duyệt là thao tác nặng trên luồng giao diện,
            // popup ThongTinChiTietCanhBao chứa MapHost nên mỗi cảnh báo khói cháy đều bị đứng ~500 ms.
            // Trình duyệt được tạo chậm khi bản đồ thực sự được hỏi vẽ lần đầu (ShowPoint / ShowTrack).
        }

        /// <summary>Tạo trình duyệt nhúng lần đầu khi bản đồ được hỏi vẽ. Trả về false nếu Chromium hỏng.</summary>
        bool DamBaoBrowser()
        {
            if (browser != null || browserFailed) return browser != null;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return false;
            if (!MapWarmup.InitializeCef()) { browserFailed = true; ShowFailed(); return false; }
            browser = new ChromiumWebBrowser { ActivateBrowserOnCreation = false, Dock = DockStyle.Fill, TabIndex = 1 };
            browser.JavascriptMessageReceived += Browser_JavascriptMessageReceived;
            Controls.Add(browser);
            return true;
        }

        /// <summary>Đưa bản đồ tới điểm cần xem (gọi được cả khi cửa sổ chưa hiện).</summary>
        public void ShowPoint(PointLatLng target, int zoomLevel, bool showPin)
        {
            point = target;
            trackScript = null;
            zoom = zoomLevel;
            pin = showPin;
            hasTarget = true;
            if (!DamBaoBrowser()) return;
            if (ready) Move();
            else LoadPage();
        }

        /// <summary>Vẽ hành trình: các điểm đánh số, đường nối có mũi tên; active: index của điểm cần làm nổi, -1 nếu không.</summary>
        public void ShowTrack(IList<TrackPoint> points, int active)
        {
            trackScript = MapWebPage.TrackScript(points, active);
            hasTarget = true;
            if (!DamBaoBrowser()) return;
            if (ready) Move();
            else LoadPage();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            BeginInvoke((Action)LoadPage);
        }

        async void LoadPage()
        {
            if (browser == null || !hasTarget || loading || ready || !IsHandleCreated) return;
            string url = MapWebPage.Url(AppState.configs.mapServerUrl);
            if (url == "") { ShowFailed(); return; } // chọn bản đồ offline nhưng chưa nhập link

            loading = true;
            ShowStatus(StaticPool.language == "en-US" ? "Loading map..." : "Đang tải bản đồ...");
            try
            {
                var load = await browser.LoadUrlAsync(url);
                if (IsDisposed) return;
                if (load.Success)
                {
                    var result = await browser.EvaluateScriptAsPromiseAsync(MapWebPage.PrepareScript(Compact, Pickable));
                    if (IsDisposed) return;
                    ready = result.Success && Equals(result.Result, true);
                }
                if (ready) Move();
                else ShowFailed();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không mở được trang bản đồ", ex);
                if (!IsDisposed) ShowFailed();
            }
            finally
            {
                loading = false;
            }
        }

        async new void Move()
        {
            try
            {
                await browser.EvaluateScriptAsPromiseAsync(trackScript ?? MapWebPage.MoveScript(point, zoom, pin));
                if (!IsDisposed) lblStatus.SendToBack();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không đưa được bản đồ tới tọa độ", ex);
                if (!IsDisposed) ShowFailed();
            }
        }

        void ShowStatus(string text)
        {
            lblStatus.Text = text;
            lblStatus.BringToFront();
        }

        void ShowFailed()
        {
            ShowStatus(StaticPool.language == "en-US" ? "Cannot load the map." : "Không tải được bản đồ.");
        }

        void Browser_JavascriptMessageReceived(object sender, JavascriptMessageReceivedEventArgs e)
        {
            var message = e.Message as string;
            if (message == null || IsDisposed || !IsHandleCreated) return;
            BeginInvoke((Action)(() => HandleMessage(message)));
        }

        void HandleMessage(string message)
        {
            if (message == MapWebPage.CloseMessage)
            {
                if (CloseRequested != null) CloseRequested();
                return;
            }
            if (message.StartsWith(MapWebPage.OpenPrefix, StringComparison.Ordinal))
            {
                int index;
                if (int.TryParse(message.Substring(MapWebPage.OpenPrefix.Length), out index) && MarkerOpened != null)
                    MarkerOpened(index);
                return;
            }
            if (!message.StartsWith(MapWebPage.PickPrefix, StringComparison.Ordinal)) return;

            var parts = message.Substring(MapWebPage.PickPrefix.Length).Split(',');
            PointLatLng picked;
            if (parts.Length == 2 && MapView.TryParsePoint(parts[0], parts[1], out picked) && PointPicked != null)
                PointPicked(picked);
        }
    }
}
