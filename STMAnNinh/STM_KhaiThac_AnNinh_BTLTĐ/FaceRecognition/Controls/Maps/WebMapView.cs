using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using CefSharp;
using CefSharp.WinForms;
using GMap.NET;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Logging;
using STM_KhaiThac_AnNinh.Core.Maps;

namespace STM_KhaiThac_AnNinh.Controls.Maps
{
    /// <summary>
    /// Khung bản đồ dùng chung: hiện trang bản đồ của máy chủ trong mạng LAN (cùng giao diện ở mọi chỗ).
    /// Che bằng dòng "Đang tải bản đồ" cho đến khi bản đồ vẽ xong tại điểm cần xem.
    /// </summary>
    public partial class WebMapView : UserControl
    {
        PointLatLng point;
        int zoom;
        bool pin, hasTarget, loading, ready, areaSelect;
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

        /// <summary>Đã khoanh vùng camera (tham số: CameraPoint.index của các camera trong vùng).</summary>
        public event Action<int[]> AreaSelected;

        public WebMapView()
        {
            InitializeComponent();
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;
            // tạo ở đây chứ không trong Designer: Chromium hỏng mà tạo trình duyệt thì cả form chứa bản đồ không mở được
            if (!MapWarmup.InitializeCef()) { ShowFailed(); return; }
            browser = new ChromiumWebBrowser { ActivateBrowserOnCreation = false, Dock = DockStyle.Fill, TabIndex = 1 };
            browser.JavascriptMessageReceived += Browser_JavascriptMessageReceived;
            Controls.Add(browser);
        }

        /// <summary>Đưa bản đồ tới điểm cần xem (gọi được cả khi cửa sổ chưa hiện).</summary>
        public void ShowPoint(PointLatLng target, int zoomLevel, bool showPin)
        {
            point = target;
            trackScript = null;
            zoom = zoomLevel;
            pin = showPin;
            hasTarget = true;
            if (ready) Move();
            else LoadPage();
        }

        /// <summary>Vẽ hành trình: các điểm đánh số, đường nối có mũi tên; active: index của điểm cần làm nổi, -1 nếu không.</summary>
        public void ShowTrack(IList<TrackPoint> points, int active)
        {
            trackScript = MapWebPage.TrackScript(points, active);
            hasTarget = true;
            if (ready) Move();
            else LoadPage();
        }

        /// <summary>Vẽ các camera kèm Hoàng Sa, Trường Sa. fit: thu phóng cho vừa (lần vẽ đầu khi trang tải xong luôn thu phóng).</summary>
        public void ShowCameras(IList<CameraPoint> points, bool fit)
        {
            trackScript = MapWebPage.CamerasScript(points, fit || !ready);
            hasTarget = true;
            if (ready) Move();
            else LoadPage();
        }

        /// <summary>Đưa bản đồ đang hiện tới một điểm và cắm ghim, giữ nguyên các camera đã vẽ.</summary>
        public async void FocusPoint(PointLatLng target, int zoomLevel)
        {
            if (!ready) return;
            try { await browser.EvaluateScriptAsPromiseAsync(MapWebPage.MoveScript(target, zoomLevel, true)); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Không đưa được bản đồ tới camera", ex); }
        }

        /// <summary>Bật/tắt khoanh vùng camera bằng Shift + kéo chuột trái.</summary>
        public async void SetAreaSelect(bool enabled)
        {
            areaSelect = enabled;
            if (!ready) return;
            try { await browser.EvaluateScriptAsPromiseAsync(MapWebPage.AreaSelectScript(enabled)); }
            catch (Exception ex) { AppLog.Add(LogType.Error, LogModule.UI, "Không bật được chế độ chọn nhiều camera", ex); }
        }

        /// <summary>Ảnh phần bản đồ đang hiện, kèm ghim; null nếu bản đồ chưa vẽ được.</summary>
        public async Task<Bitmap> CaptureAsync()
        {
            if (!ready) return null;
            var result = await browser.EvaluateScriptAsPromiseAsync(MapWebPage.SnapshotScript, TimeSpan.FromSeconds(10));
            var data = result.Success ? result.Result as string : null;
            if (data == null) return null;
            byte[] png = Convert.FromBase64String(data);
            using (var stream = new MemoryStream(png))
            using (var image = Image.FromStream(stream))
                return new Bitmap(image);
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
                if (ready)
                {
                    Move();
                    if (areaSelect) SetAreaSelect(true);
                }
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

        async void Move()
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
            if (message.StartsWith(MapWebPage.AreaPrefix, StringComparison.Ordinal))
            {
                var indexes = new List<int>();
                foreach (var part in message.Substring(MapWebPage.AreaPrefix.Length).Split(','))
                {
                    int i;
                    if (int.TryParse(part, out i)) indexes.Add(i);
                }
                if (indexes.Count > 0 && AreaSelected != null) AreaSelected(indexes.ToArray());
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
