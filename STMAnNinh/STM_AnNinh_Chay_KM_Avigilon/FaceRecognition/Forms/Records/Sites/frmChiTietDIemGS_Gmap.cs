using GMap.NET.MapProviders;
using GMap.NET;
using System;
using System.Windows.Forms;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using STM_AnNinh.Core.Logging;
using STM_AnNinh.Core.Maps;

namespace STM_AnNinh.Forms.Records.Sites
{
    public partial class frmChiTietDIemGS_Gmap : Form
    {
        private double kinhDo = 0.0;
        public double KinhDo { get { return kinhDo; } set { kinhDo = value ; } }

        private double viDo = 0.0;
        public double ViDo { get { return viDo; } set { viDo = value; } }

        private System.Drawing.Image imageGmap = null;
        public System.Drawing.Image ImageGmap { get { return imageGmap; }  }

        private bool onlyDisplayInform = false;
        public bool OnlyDisplayInform { get { return onlyDisplayInform; } set { onlyDisplayInform = value; } }

        GMapOverlay markers = new GMapOverlay("markers");

        public frmChiTietDIemGS_Gmap()
        {
            InitializeComponent();
            if (STM_AnNinh.Core.Common.StaticPool.language == "en-US")
            {
                Text = "Choose coordinates"; label9.Text = "Longitude"; label13.Text = "Latitude";
                lblHint.Text = "Right-click the map to choose a location.";
                btnOK.Text = "OK"; btnCancel.Text = "Cancel";
            }
        }



        private void frmChiTietDIemGS_Gmap_Load(object sender, EventArgs e)
        {
            txtViDo.Text = viDo.ToString();
            txtKinhDo.Text = kinhDo.ToString();
            bool hasPoint = kinhDo != 0.0 && viDo != 0.0;
            // chưa có tọa độ thì mở ở Hà Nội
            var center = hasPoint ? new PointLatLng(viDo, kinhDo) : new PointLatLng(21.0285, 105.8542);
            int zoom = hasPoint ? MapView.EventZoom : 12;

            map.Visible = !MapView.IsConfigured;
            mapView.Visible = MapView.IsConfigured;
            if (MapView.IsConfigured)
            {
                mapView.Pickable = !onlyDisplayInform;
                mapView.PointPicked += SetPoint;
                mapView.CloseRequested += Close;
                mapView.ShowPoint(center, zoom, hasPoint);
                return;
            }

            // chưa cấu hình máy chủ bản đồ: dùng Google Maps (cần internet)
            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.MapProvider = GMapProviders.GoogleMap;
            map.MinZoom = 5;
            map.MaxZoom = 150;
            map.DragButton = MouseButtons.Left;
            map.ShowCenter = false;
            map.Position = center;
            map.Zoom = zoom;
            map.Overlays.Add(markers);
            if (hasPoint) ShowMarker(center);
        }

        void ShowMarker(PointLatLng point)
        {
            markers.Markers.Clear();
            markers.Markers.Add(new GMarkerGoogle(point, GMarkerGoogleType.red_dot));
        }

        void SetPoint(PointLatLng point)
        {
            viDo = point.Lat;
            kinhDo = point.Lng;
            txtViDo.Text = viDo.ToString();
            txtKinhDo.Text = kinhDo.ToString();
        }

        private void map_MouseDown(object sender, MouseEventArgs e)
        {
            if (!onlyDisplayInform && e.Button == MouseButtons.Right)
            {
                var point = map.FromLocalToLatLng(e.X, e.Y);
                SetPoint(point);
                ShowMarker(point);
            }
        }

        // ảnh bản đồ kèm ghim được lưu làm ảnh bản đồ của điểm giám sát
        private async void btnOK_Click(object sender, EventArgs e)
        {
            btnOK.Enabled = false;
            try
            {
                if (kinhDo != 0.0 && viDo != 0.0)
                    imageGmap = MapView.IsConfigured ? await mapView.CaptureAsync() : map.ToImage();
            }
            catch (Exception ex)
            {
                AppLog.Add(LogType.Error, LogModule.UI, "Không chụp được ảnh bản đồ", ex);
            }
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
