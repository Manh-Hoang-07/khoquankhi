using System;
using System.Windows.Forms;
using CefSharp;
using GMap.NET;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Maps;

namespace STM_AnNinh.Forms.Maps
{
    /// <summary>
    /// Cửa sổ bản đồ lớn tại một tọa độ. Hiện ngay bản đồ ảnh (GMap), đồng thời tải trang bản đồ chi tiết của
    /// máy chủ; vẽ được thì đưa trang đó lên trên, không được (máy không vẽ nổi, trang lỗi) thì giữ bản đồ ảnh.
    /// </summary>
    public partial class LocationMapForm : Form
    {
        readonly PointLatLng point;

        public LocationMapForm() : this(new PointLatLng(21.0285, 105.8542))
        {
        }

        public LocationMapForm(PointLatLng point)
        {
            InitializeComponent();
            this.point = point;
            if (StaticPool.language == "en-US") Text = "Map";
            lblCoordinates.Text = MapView.Format(point);
            MapView.Show(map, point, MapView.EventZoom);
        }

        async void LocationMapForm_Shown(object sender, EventArgs e)
        {
            try
            {
                string url = MapWebPage.Url(AppState.configs.mapServerUrl);
                if (url == "") return;
                browser.JavascriptMessageReceived += Browser_JavascriptMessageReceived;
                var load = await browser.LoadUrlAsync(url);
                if (IsDisposed || !load.Success) return;
                var result = await browser.EvaluateScriptAsPromiseAsync(MapWebPage.ShowScript(point, MapView.EventZoom));
                if (IsDisposed || !result.Success || !Equals(result.Result, true)) return;
                browser.BringToFront();
                panelBottom.SendToBack();   // giữ thanh tọa độ được xếp chỗ trước, bản đồ lấp phần còn lại
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không mở được trang bản đồ chi tiết", ex);
            }
        }

        void Browser_JavascriptMessageReceived(object sender, JavascriptMessageReceivedEventArgs e)
        {
            if (Equals(e.Message, MapWebPage.CloseMessage) && !IsDisposed)
                BeginInvoke((Action)Close);
        }

        void LocationMapForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }
    }
}
