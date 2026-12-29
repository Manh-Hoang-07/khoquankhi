using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using GMap.NET;
using GMap.NET.Geometry;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using STM_AnNinh.Core.Maps;

namespace STM_AnNinh.Controls.Maps
{
    /// <summary>Khung bản đồ hiện một tọa độ hoặc một hành trình, theo loại bản đồ chọn trong Tùy chọn: máy chủ trong mạng LAN hoặc Google Maps.</summary>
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
            webMap.MarkerOpened += index => { if (MarkerOpened != null) MarkerOpened(index); };
        }

        /// <summary>Bấm đúp vào một điểm của hành trình (tham số: TrackPoint.index).</summary>
        public event Action<int> MarkerOpened;

        string trackKey = "";
        bool googleTrackReady;

        /// <summary>Vẽ hành trình: các điểm đánh số, đường nối; active: index của điểm cần làm nổi, -1 nếu không.</summary>
        public void ShowTrack(IList<TrackPoint> points, int active)
        {
            bool offline = MapView.UseOffline;
            webMap.Visible = offline;
            googleMap.Visible = !offline;
            if (offline)
            {
                webMap.ShowTrack(points, active);
                return;
            }

            if (!googleTrackReady)
            {
                googleTrackReady = true;
                GoogleMapSetup.Apply(googleMap);
                googleMap.OnMarkerDoubleClick += (marker, e) =>
                {
                    if (marker.Tag is int && MarkerOpened != null) MarkerOpened((int)marker.Tag);
                };
            }

            googleMap.Overlays.Clear();
            var overlay = new GMapOverlay("track");
            if (points.Count > 1)
                overlay.Routes.Add(new GMapRoute(points.Select(p => new PointLatLng(p.lat, p.lng)), "track") { Stroke = new Pen(Color.DarkBlue, 4) });

            // các lần xuất hiện cùng tọa độ gộp vào một điểm
            foreach (var place in points.GroupBy(p => new { p.lat, p.lng }))
            {
                TrackPoint chosen = place.FirstOrDefault(p => p.index == active);
                var numbers = place.Select(p => p.number.ToString()).ToList();
                string label = numbers.Count > 4 ? string.Join(", ", numbers.Take(3)) + ", …" : string.Join(", ", numbers);
                var marker = new GMarkerGoogle(new PointLatLng(place.Key.lat, place.Key.lng), Badge(label, chosen != null))
                {
                    Tag = (chosen ?? place.First()).index,
                    ToolTipText = string.Join("\n", place.Select(p => p.title + "\n" + p.detail))
                };
                marker.Offset = new Point(-marker.Size.Width / 2, -marker.Size.Height / 2);
                overlay.Markers.Add(marker);
            }
            googleMap.Overlays.Add(overlay);

            // hành trình mới thì thu phóng cho vừa; chỉ đổi điểm đang chọn thì đưa nó ra giữa
            string key = string.Join(";", points.Select(p => p.lat + "," + p.lng + "," + p.number));
            TrackPoint activePoint = points.FirstOrDefault(p => p.index == active);
            if (activePoint != null)
            {
                if (key != trackKey) googleMap.Zoom = 16;
                googleMap.Position = new PointLatLng(activePoint.lat, activePoint.lng);
            }
            else if (points.Count > 0)
            {
                googleMap.ZoomAndCenterMarkers("track");
                if (googleMap.Zoom > 16) googleMap.Zoom = 16;
            }
            trackKey = key;
        }

        static Bitmap Badge(string text, bool chosen)
        {
            using (var font = new Font("Segoe UI", 9F, FontStyle.Bold))
            {
                int width = Math.Max(26, TextRenderer.MeasureText(text, font).Width + 10);
                var image = new Bitmap(width, 26);
                using (var g = Graphics.FromImage(image))
                using (var path = new GraphicsPath())
                using (var fill = new SolidBrush(chosen ? Color.FromArgb(229, 57, 53) : Color.FromArgb(21, 101, 192)))
                using (var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    path.AddArc(1, 1, 23, 23, 90, 180);
                    path.AddArc(width - 25, 1, 23, 23, 270, 180);
                    path.CloseFigure();
                    g.FillPath(fill, path);
                    g.DrawPath(Pens.White, path);
                    g.DrawString(text, font, Brushes.White, new RectangleF(0, 0, width, 26), format);
                }
                return image;
            }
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
