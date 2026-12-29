using GMap.NET.MapProviders;
using GMap.NET;
using GMap.NET.Geometry;
using System;
using System.Windows.Forms;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using STM_KhaiThac_AnNinh.Core.Maps;

namespace STM_KhaiThac_AnNinh.Forms.Records.Sites
{
    public partial class frmChiTietDIemGS_Gmap : Form
    {
        private double kinhDo = 0.0;
        public double KinhDo { get { return kinhDo; } set { kinhDo = value ; } }

        private double viDo = 0.0;
        public double ViDo { get { return viDo; } set { viDo = value; } }

        private bool onlyDisplayInform = false;
        public bool OnlyDisplayInform { get { return onlyDisplayInform; } set { onlyDisplayInform = value; } }

        GMapOverlay markers = new GMapOverlay("markers");

        public frmChiTietDIemGS_Gmap()
        {
            InitializeComponent();
            if (STM_KhaiThac_AnNinh.Core.Common.StaticPool.language == "en-US")
            {
                Text = "Choose coordinates"; label9.Text = "Longitude"; label13.Text = "Latitude";
                lblHint.Text = "Right-click the map to choose a location.";
                btnOK.Text = "OK"; btnCancel.Text = "Cancel";
            }
        }



        private void frmChiTietDIemGS_Gmap_Load(object sender, EventArgs e)
        {
            txtViDo.Text = MapView.FormatCoordinate(viDo);
            txtKinhDo.Text = MapView.FormatCoordinate(kinhDo);
            bool hasPoint = kinhDo != 0.0 && viDo != 0.0;
            // chưa có tọa độ thì mở ở Hà Nội
            var center = hasPoint ? new PointLatLng(viDo, kinhDo) : new PointLatLng(21.0285, 105.8542);
            int zoom = hasPoint ? MapView.EventZoom : 12;

            map.Visible = !MapView.UseOffline;
            mapView.Visible = MapView.UseOffline;
            if (MapView.UseOffline)
            {
                mapView.Pickable = !onlyDisplayInform;
                mapView.PointPicked += SetPoint;
                mapView.CloseRequested += Close;
                mapView.ShowPoint(center, zoom, hasPoint);
                return;
            }

            // Tùy chọn chọn Google Maps (cần internet)
            GoogleMapSetup.Apply(map);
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
            viDo = Math.Round(point.Lat, 6);
            kinhDo = Math.Round(point.Lng, 6);
            txtViDo.Text = MapView.FormatCoordinate(viDo);
            txtKinhDo.Text = MapView.FormatCoordinate(kinhDo);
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

        private void btnOK_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
