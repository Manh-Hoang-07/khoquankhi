using System.Windows.Forms;
using GMap.NET;
using GMap.NET.Geometry;
using STM_KhaiThac_AnNinh.Core.Common;
using STM_KhaiThac_AnNinh.Core.Maps;

namespace STM_KhaiThac_AnNinh.Forms.Maps
{
    /// <summary>Cửa sổ bản đồ lớn tại một tọa độ.</summary>
    public partial class LocationMapForm : Form
    {
        public LocationMapForm() : this(new PointLatLng(21.0285, 105.8542))
        {
        }

        public LocationMapForm(PointLatLng point)
        {
            InitializeComponent();
            if (StaticPool.language == "en-US") Text = "Map";
            lblCoordinates.Text = MapView.Format(point);
            mapView.CloseRequested += Close;
            mapView.ShowPoint(point, MapView.EventZoom, true);
        }

        void LocationMapForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape) Close();
        }
    }
}
