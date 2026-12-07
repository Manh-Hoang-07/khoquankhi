using GMap.NET.MapProviders;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using STM_KhaiThac_AnNinh.Core;
using System.Runtime.InteropServices;

namespace STM_KhaiThac_AnNinh.Forms.Records
{
    public partial class frmChiTietDIemGS_Gmap : Form
    {
        private double kinhDo = 0.0;
        public double KinhDo { get { return kinhDo; } set { kinhDo = value; } }

        private double viDo = 0.0;
        public double ViDo { get { return viDo; } set { viDo = value; } }

        private System.Drawing.Image imageGmap = null;
        public System.Drawing.Image ImageGmap { get { return imageGmap; } }

        private bool onlyDisplayInform = false;
        public bool OnlyDisplayInform { get { return onlyDisplayInform; } set { onlyDisplayInform = value; } }

        public frmChiTietDIemGS_Gmap()
        {
            InitializeComponent();
            lblTieuDe.BackColor = StaticPool.SilverSeaColors.Color_PanelTop;

        }


        GMapOverlay markers = new GMapOverlay("markers");

        private void frmChiTietDIemGS_Gmap_Load(object sender, EventArgs e)
        {

            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 150;//Maximum Zoom
            map.Zoom = 12;

            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;
            map.SetPositionByKeywords("Hanoi, Vietnam");
            markers.Markers.Clear();
            map.Overlays.Add(markers);

            txtViDo.Text = viDo.ToString();
            txtKinhDo.Text = kinhDo.ToString();

            if (kinhDo != 0.0 && viDo != 0.0)
            {
                double lat = viDo;
                double lng = kinhDo;
                map.Position = new PointLatLng(lat, lng);
                GMapMarker marker = new GMarkerGoogle(new PointLatLng(lat, lng), GMarkerGoogleType.red_dot);
                markers.Markers.Clear();
                markers.Markers.Add(marker);
                map.Overlays.Add(markers);
            }

            if (onlyDisplayInform)
            {
                lblTieuDe.BackColor = Color.DarkOrange;
            }
        }

        private void map_MouseDown(object sender, MouseEventArgs e)
        {

            if (!onlyDisplayInform)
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
