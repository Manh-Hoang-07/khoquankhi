using System;
using System.Windows.Forms;
using GMap.NET;
using STM_KhaiThac_AnNinh.Core;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Maps;
using STM_KhaiThac_AnNinh.Forms.Maps;

namespace STM_KhaiThac_AnNinh.Controls.Maps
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
            mapView.ShowPoint(point, MapView.EventZoom, true);
            return true;
        }

        void btnEnlarge_Click(object sender, EventArgs e)
        {
            using (var f = new LocationMapForm(point))
                f.ShowDialog(FindForm());
        }
    }
}
