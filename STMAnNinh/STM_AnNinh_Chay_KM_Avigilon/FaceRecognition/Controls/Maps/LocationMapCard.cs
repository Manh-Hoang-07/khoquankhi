using System;
using System.Windows.Forms;
using GMap.NET;
using STM_AnNinh.Core;
using STM_AnNinh.Core.Common;
using STM_AnNinh.Core.Maps;
using STM_AnNinh.Forms.Maps;

namespace STM_AnNinh.Controls.Maps
{
    /// <summary>Ô bản đồ trong form chi tiết sự kiện: ghim tại tọa độ sự kiện, có nút phóng to.</summary>
    public partial class LocationMapCard : UserControl
    {
        PointLatLng point;

        public LocationMapCard()
        {
            InitializeComponent();
            if (StaticPool.language == "en-US")
            {
                btnEnlarge.Text = "Enlarge";
                lblMessage.Text = "Cannot reach the map server.";
            }
        }

        /// <summary>
        /// Hiện bản đồ tại tọa độ. Ẩn cả ô nếu sự kiện không có tọa độ hoặc chưa cấu hình máy chủ bản đồ.
        /// Trả về true nếu có hiện bản đồ.
        /// </summary>
        public bool ShowLocation(string latitude, string longitude)
        {
            bool show = MapView.TryParsePoint(latitude, longitude, out point) && MapView.IsConfigured;
            Visible = show;
            if (!show) return false;

            lblCoordinates.Text = MapView.Format(point);
            MapView.Show(map, point, MapView.EventZoom);
            CheckServer();
            return true;
        }

        async void CheckServer()
        {
            string error = await MapServer.CheckAsync(AppState.configs.mapServerUrl);
            if (!IsDisposed) lblMessage.Visible = error != null;
        }

        void btnEnlarge_Click(object sender, EventArgs e)
        {
            using (var f = new LocationMapForm(point))
                f.ShowDialog(FindForm());
        }
    }
}
