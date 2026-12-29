using System;
using System.ComponentModel;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.Geometry;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using STM_KhaiThac_AnNinh.Core.Maps;

namespace STM_KhaiThac_AnNinh.Controls.Maps
{
    /// <summary>Khung bản đồ hiện một tọa độ, theo loại bản đồ chọn trong Tùy chọn: máy chủ trong mạng LAN hoặc Google Maps.</summary>
    public partial class MapHost : UserControl
    {
        readonly GMapOverlay markers = new GMapOverlay("markers");

        /// <summary>Ô nhỏ: ẩn các nút trên bản đồ.</summary>
        [DefaultValue(false)]
        public bool Compact
        {
            get { return webMap.Compact; }
            set { webMap.Compact = value; }
        }

        /// <summary>Bấm Esc khi đang thao tác trên bản đồ offline (bản đồ Google để form tự bắt phím).</summary>
        public event Action CloseRequested;

        public MapHost()
        {
            InitializeComponent();
            webMap.CloseRequested += () => { if (CloseRequested != null) CloseRequested(); };
        }

        public void ShowPoint(PointLatLng point, int zoom, bool pin)
        {
            bool offline = MapView.UseOffline;
            webMap.Visible = offline;
            googleMap.Visible = !offline;
            if (offline)
            {
                webMap.ShowPoint(point, zoom, pin);
                return;
            }

            GoogleMapSetup.Apply(googleMap);
            if (!googleMap.Overlays.Contains(markers)) googleMap.Overlays.Add(markers);
            markers.Markers.Clear();
            if (pin) markers.Markers.Add(new GMarkerGoogle(point, GMarkerGoogleType.red_dot));
            googleMap.Zoom = zoom;
            googleMap.Position = point;
        }
    }
}
