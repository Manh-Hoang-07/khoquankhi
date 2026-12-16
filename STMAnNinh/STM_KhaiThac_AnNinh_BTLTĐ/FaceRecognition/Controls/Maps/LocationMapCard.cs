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
        bool hasLocation;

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
            bool show = MapView.TryParsePoint(latitude, longitude, out point) && (!MapView.UseOffline || MapView.IsConfigured);
            hasLocation = show;
            Visible = show;
            if (!show)
            {
                FitScroll();
                return false;
            }

            lblCoordinates.Text = MapView.Format(point);
            lblAttribution.Visible = MapView.UseOffline; // dòng ghi nguồn của bản đồ offline; Google tự ghi nguồn
            mapView.ShowPoint(point, MapView.EventZoom, true);
            FitScroll();
            GrowWindow();
            return true;
        }

        /// <summary>Có bản đồ thì cửa sổ cao thêm để cột bên trái đỡ phải cuộn (không vượt quá màn hình).</summary>
        void GrowWindow()
        {
            const int heightWithMap = 930;
            var form = FindForm();
            if (form == null || form.WindowState != FormWindowState.Normal) return;
            var area = Screen.FromControl(form).WorkingArea;
            int height = Math.Min(heightWithMap, area.Height);
            if (form.Height >= height) return;
            form.Height = height;
            if (form.Visible) form.Top = area.Top + (area.Height - height) / 2;
        }

        // Cột chi tiết là TableLayoutPanel có hàng co giãn ở cuối: nó không tự hiện thanh cuộn khi ô bản đồ
        // làm cột dài quá cửa sổ, nên phải báo cho cột biết chiều cao cần có.
        protected override void OnLocationChanged(EventArgs e)
        {
            base.OnLocationChanged(e);
            FitScroll();
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            FitScroll();
        }

        void FitScroll()
        {
            var column = Parent as TableLayoutPanel;
            if (column == null) return;
            int height = hasLocation ? Bottom - column.AutoScrollPosition.Y + column.Padding.Bottom : 0;
            if (column.AutoScrollMinSize.Height != height) column.AutoScrollMinSize = new System.Drawing.Size(0, height);
        }

        void btnEnlarge_Click(object sender, EventArgs e)
        {
            using (var f = new LocationMapForm(point))
                f.ShowDialog(FindForm());
        }
    }
}
