using GMap.NET.MapProviders;
using GMap.NET;
using System;
using System.Windows.Forms;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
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

            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = MapView.IsConfigured ? MapView.MaxZoom : 150;//Maximum Zoom
            map.Zoom = 12;

            map.DragButton = MouseButtons.Left;
            map.ShowCenter = false;
            if (MapView.IsConfigured)
                MapView.UseServer(map);
            else
            {
                // chưa cấu hình máy chủ bản đồ: dùng Google Maps (cần internet)
                GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
                GMaps.Instance.Mode = AccessMode.ServerAndCache;
                map.CacheLocation = @"cache";
                map.MapProvider = GMapProviders.GoogleMap;
            }
            map.Position = new PointLatLng(21.0285, 105.8542);   // Hà Nội, khi chưa có tọa độ
            markers.Markers.Clear();
            map.Overlays.Add(markers);

            txtViDo.Text = viDo.ToString();
            txtKinhDo.Text = kinhDo.ToString();

            if (kinhDo != 0.0 && viDo != 0.0)
            {
                double lat = viDo ;
                double lng = kinhDo;
                map.Position = new PointLatLng(lat, lng);
                GMapMarker marker = new GMarkerGoogle(new PointLatLng(lat, lng), GMarkerGoogleType.red_dot);
                markers.Markers.Clear();
                markers.Markers.Add(marker);
                map.Overlays.Add(markers);
            }

            if (onlyDisplayInform)
            {
               
            }
        }

        private void map_MouseDown(object sender, MouseEventArgs e)
        {

            if (! onlyDisplayInform)
            {
                if (e.Button == MouseButtons.Right)
                {
                    imageGmap = null;
                    var point = map.FromLocalToLatLng(e.X, e.Y);
                    double lat = viDo = point.Lat;
                    double lng = kinhDo = point.Lng;
                    txtViDo.Text = lat.ToString();
                    txtKinhDo.Text = lng.ToString();
                    GMapMarker marker = new GMarkerGoogle(new PointLatLng(lat, lng), GMarkerGoogleType.red_dot);
                    markers.Markers.Clear();
                    markers.Markers.Add(marker);
                    map.Overlays.Add(markers);
                    imageGmap = map.ToImage();

                }
            }

        }

        private void btnOK_Click(object sender, EventArgs e)
        { 
            this.DialogResult = DialogResult.OK;
            this.Close();
        }


        
    }
}
