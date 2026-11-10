using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SilverSea.Video.Tools;
using System.Globalization;
using Newtonsoft.Json;
using SilverSea.Untilities;
using Nest;
using System.Diagnostics;
using System.Data.Entity.Core.Common.CommandTrees.ExpressionBuilder;
using GMap.NET.MapProviders;
using GMap.NET;
using GMap.NET.WindowsForms.Markers;
using GMap.NET.WindowsForms;
using System.Drawing.Drawing2D;
using AnalogClock;
using LiveCharts.Configurations;

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBaoCaoVuViecTracking2 : Form
    {
        public bool isCoBienSo = false;
        private List<DoiTuongChonTracking> listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();
        public List<DoiTuongChonTracking> ListDoiTuongChonTrackings
        {
            get { return listDoiTuongChonTrackings; }
            set { listDoiTuongChonTrackings = value; }
        }

        public frmBaoCaoVuViecTracking2()
        {
            InitializeComponent();

        }

        private void FullScreen()
        {
            //flpDoiChieu.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            dataGridView.Anchor = AnchorStyles.Left | AnchorStyles.Top;

            //// save window position
            //this.FormBorderStyle = FormBorderStyle.None;
            //this.WindowState = FormWindowState.Maximized;
            //Win32.SetWinFullScreen(this.Handle, 0, 0);

        }
        private void frmEventList_Load(object sender, EventArgs e)
        {
            FullScreen();

            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 100;//Maximum Zoom
            map.Zoom = 12;

            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;
            map.SetPositionByKeywords("Công an Thành phố Hồ Chí Minh, Vietnam");

            if (listDoiTuongChonTrackings.Count > 0)
            {
                dataGridView.Columns["BienSoColumn"].Visible = isCoBienSo;
                for (int i = 0; i < listDoiTuongChonTrackings.Count; i++)
                {
                    listDoiTuongChonTrackings[i].stt = (i + 1).ToString();
                    int stt = i + 1;
                    Int64 idEvent = listDoiTuongChonTrackings[i].idEvent;
                    DateTime EventDateTime = listDoiTuongChonTrackings[i].ngaygio;
                    string ngay = EventDateTime.ToString("dd/MM/yyyy");
                    string gio = EventDateTime.ToString("HH:mm:ss");
                    string bienso = listDoiTuongChonTrackings[i].bienSo;
                    string vitri = listDoiTuongChonTrackings[i].vitri;
                    string kinhdo = listDoiTuongChonTrackings[i].kinhdo.ToString();
                    string vido = listDoiTuongChonTrackings[i].vido.ToString();
                    string ghichu = "";
                    string trangthai = "";

                    dataGridView.Rows.Add(stt.ToString(), true, idEvent, ngay, gio, bienso, vitri, kinhdo, vido, ghichu, trangthai);
                }

                Tracking();

                //for (int i = 0; i < 5; i++)
                //{
                //    int stt = i + 1;
                //    Int64 idEvent = Convert.ToInt64(stt);
                //    DateTime EventDateTime = DateTime.Now;
                //    string ngay = EventDateTime.ToString("dd/MM/yyyy");
                //    string gio = EventDateTime.ToString("HH:mm:ss");
                //    string bienso = "30A-12346";
                //    string vitri = "Vị trí " + i.ToString();
                //    string kinhdo = "106.230712";
                //    string vido = "21.286865";
                //    string ghichu = "";
                //    string trangthai = "";

                //    if (i == 0)
                //    {
                //        kinhdo = "106.230712";
                //        vido = "21.286865";
                //    }
                //    else if (i == 1)
                //    {
                //        kinhdo = "106.107819";
                //        vido = "21.228603";
                //    }
                //    else if (i == 2)
                //    {
                //        kinhdo = "106.108753";
                //        vido = "21.229654";
                //    }
                //    else if (i == 3)
                //    {
                //        kinhdo = "106.384018";
                //        vido = "21.301852";
                //    }
                //    else if (i == 4)
                //    {
                //        kinhdo = "106.19724";
                //        vido = "21.273578";
                //    }
                //    dataGridView.Rows.Add(stt.ToString(), true, idEvent, ngay, gio, bienso, vitri, kinhdo, vido, ghichu, trangthai);

                //}
            }
        }

        private void dataGridView1_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void dataGridView1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        private void btnCopyAnh_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                markers.Markers.Clear();
                listViTriHienThi_0.Clear();
                listViTriHienThi_1.Clear();
                listViTriHienThi_2.Clear();
                listViTriHienThi_3.Clear();
                listViTriHienThi_4.Clear();
                if (dataGridView.Width < 1000)
                {
                    //idCurrentCamSetActive = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDColumn"].Value.ToString());
                    //btnHienBanDo_Click(null, null);
                    if (dataGridView.CurrentRow.Cells["ViDoColumn"].Value.ToString() != "" && dataGridView.CurrentRow.Cells["KinhDoColumn"].Value.ToString() != "")
                    {
                        sttCurrentCamSetActive = dataGridView.CurrentRow.Cells["STTColumn"].Value.ToString();
                        int stt_int = Convert.ToInt32(dataGridView.CurrentRow.Cells["STTColumn"].Value.ToString());
                        double vido = Convert.ToDouble(dataGridView.CurrentRow.Cells["ViDoColumn"].Value.ToString());
                        double kinhDo = Convert.ToDouble(dataGridView.CurrentRow.Cells["KinhDoColumn"].Value.ToString());
                        PointLatLng point = new PointLatLng(vido, kinhDo);

                        Tracking2(point, stt_int);
                        map.Position = point;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }


        public void hienThongTin(DataGridViewRow row)
        {

        }

        private class BaoCaoSuKien
        {
            // constructor
            public BaoCaoSuKien()
            {
                commandDK = "";
                listDateTimeTimKiems = new List<ListDateTimeTimKiem>();
            }

            public string commandDK { get; set; }
            public List<ListDateTimeTimKiem> listDateTimeTimKiems { get; set; }
        }

        private void btnHienChonTracking_Click(object sender, EventArgs e)
        {
            try
            {
                markers.Markers.Clear();
                listViTriHienThi_0.Clear();
                listViTriHienThi_1.Clear();
                listViTriHienThi_2.Clear();
                listViTriHienThi_3.Clear();
                listViTriHienThi_4.Clear();

                listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();

                //bỏ qua tích chọn tất cả

                for (int i = 0; i < dataGridView.Rows.Count; i++)
                {
                    bool isChonIn = Convert.ToBoolean(dataGridView.Rows[i].Cells["ChonColumn"].Value.ToString());
                    if (isChonIn)
                    {
                        DoiTuongChonTracking doiTuongChonTracking = new DoiTuongChonTracking();
                        doiTuongChonTracking.stt = dataGridView.Rows[i].Cells["STTColumn"].Value.ToString();
                        doiTuongChonTracking.loaiBaoCao = 1;

                        string ngayString = dataGridView.Rows[i].Cells["DateColumn"].Value.ToString();
                        string gioString = dataGridView.Rows[i].Cells["TimeColumn"].Value.ToString();

                        doiTuongChonTracking.ngaygio = DateTime.ParseExact(ngayString + " " + gioString, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

                        doiTuongChonTracking.tenbang = "tblEventVuViecTracking";
                        doiTuongChonTracking.idElasticBienSo = dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString();
                        doiTuongChonTracking.bienSo = dataGridView.Rows[i].Cells["BienSoColumn"].Value.ToString();
                        doiTuongChonTracking.vitri = dataGridView.Rows[i].Cells["ViTriColumn"].Value.ToString();
                        //doiTuongChonTracking.vehicleimagepath = dataGridView.Rows[i].Cells["FileAnhColumn"].Value.ToString();
                        string command = "select top(1) VehicleImagePath from tblEventVuViecTracking where ID = " + dataGridView.Rows[i].Cells["IDEventColumn"].Value.ToString();
                        //object ob = MainForm.configs.databaseConnection_AN.GetValue(command);
                        //if (ob != null && ob.ToString() != "")
                        //    doiTuongChonTracking.vehicleimagepath = ob.ToString();

                        double kinhDoDouble = 0;
                        double.TryParse(dataGridView.Rows[i].Cells["KinhDoColumn"].Value.ToString(), out kinhDoDouble);
                        doiTuongChonTracking.kinhdo = kinhDoDouble;
                        double viDoDouble = 0;
                        double.TryParse(dataGridView.Rows[i].Cells["ViDoColumn"].Value.ToString(), out viDoDouble);
                        doiTuongChonTracking.vido = viDoDouble;

                        listDoiTuongChonTrackings.Add(doiTuongChonTracking);
                    }
                }

                if (listDoiTuongChonTrackings.Count > 0)
                {
                    //xắp xếp lại theo ngày giờ
                    listDoiTuongChonTrackings = listDoiTuongChonTrackings.OrderBy(o => (o.ngaygio)).ToList();

                    //dataGridView.Width = 828;

                    //frmBaoCaoTracking3 f = new frmBaoCaoTracking3();
                    //f.isFullscreen = true;
                    //f.ListDoiTuongChonTrackings = listDoiTuongChonTrackings;
                    //f.TopLevel = false;
                    //panelBanDo.Controls.Add(f);
                    //f.Show();
                    map.Zoom = 12;
                    Tracking();
                }
                //else
                //{
                //    frmMessage frm = new frmMessage();
                //    frm.Message = StaticPool.language != "en-US" ? "Chưa chọn đối tượng tracking" : "You need to choose an object to track";
                //    frm.ShowDialog();
                //}



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void dataGridView_CellMouseUp(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.ColumnIndex == dataGridView.Columns["ChonColumn"].Index)
            {
                dataGridView.EndEdit();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }


        private void HienThongTinTheoCurrentVuViec()
        {
            try
            {
                dataGridView.Rows.Clear();

                //if (currentIDVuViec >= 0)
                //{
                //    string command = "select * from tblEventVuViecTracking where IDVuViec = " + currentIDVuViec + " order by EventDateTime";
                //    DataTable dt = MainForm.configs.databaseConnection_AN.GetTable(command);
                //    if (dt != null && dt.Rows.Count > 0)
                //    {
                //        for (int i = 0; i < dt.Rows.Count; i++)
                //        {
                //            DataRow dtr = dt.Rows[i];
                //            int stt = i + 1;
                //            Int64 idEvent = Convert.ToInt64(dtr["ID"].ToString());
                //            DateTime EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                //            string ngay = EventDateTime.ToString("dd/MM/yyyy");
                //            string gio = EventDateTime.ToString("HH:mm:ss");
                //            string bienso = dtr["PlateNumber"].ToString();
                //            string vitri = dtr["ViTri"].ToString();
                //            string kinhdo = dtr["KinhDo"].ToString();
                //            string vido = dtr["ViDo"].ToString();
                //            string ghichu = dtr["GhiChu"].ToString();
                //            string trangthai = "Cam AI";
                //            if (dtr["ThongTinDuLieu"].ToString() == "1")
                //            {
                //                trangthai = "";
                //            }
                //            dataGridView.Rows.Add(stt.ToString(), true, idEvent, ngay, gio, bienso, vitri, kinhdo, vido, ghichu, trangthai);
                //            dataGridView.CurrentCell = dataGridView[0, dataGridView.RowCount - 1];
                //            if(trangthai == "")
                //                dataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.DarkGray;
                //            else
                //                dataGridView.CurrentRow.DefaultCellStyle.BackColor = Color.White;
                //        }
                //    }
                //}
            }
            catch (Exception ex)
            {
                Configuration.logger.Information(ex.ToString());
            }
        }

        private void btSuaEventVuViec_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        //private List<DoiTuongChonTracking> listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();
        public void RefreshMap()
        {
            map.Zoom--;
            map.Zoom++;
        }
        private void LoadMap(PointLatLng point)
        {
            map.Position = point;
        }
        GMapOverlay markers = new GMapOverlay("markers");
        string sttCurrentCamSetActive = "";

        List<GMarkerGoogle> listViTriHienThi_0 = new List<GMarkerGoogle>();
        List<GMarkerGoogle> listViTriHienThi_1 = new List<GMarkerGoogle>();
        List<GMarkerGoogle> listViTriHienThi_2 = new List<GMarkerGoogle>();
        List<GMarkerGoogle> listViTriHienThi_3 = new List<GMarkerGoogle>();
        List<GMarkerGoogle> listViTriHienThi_4 = new List<GMarkerGoogle>();

        int count_TrungLap = 0;
        private void AddMarker2(PointLatLng pointToAdd, string stt, string ngayGio, string tenCam, int sothutu, bool isCamOnly = false)
        {
            try
            {
                count_TrungLap = 0;
                //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");
                Bitmap bmpMarker = Properties.Resources.vitri;

                //check trung lap toa do

                if (markers.Markers.Count > 0)
                {
                    foreach (GMarkerGoogle marker_ in markers.Markers)
                    {
                        if (pointToAdd.Lat == marker_.Position.Lat && pointToAdd.Lng == marker_.Position.Lng)
                        {
                            count_TrungLap++;
                        }
                    }
                }
                if (count_TrungLap == 0)
                {
                    if (sothutu == 1)
                        bmpMarker = Properties.Resources.vitri1;
                    else if (sothutu == 2)
                        bmpMarker = Properties.Resources.vitri2;
                    else if (sothutu == 3)
                        bmpMarker = Properties.Resources.vitri3;
                    else if (sothutu == 4)
                        bmpMarker = Properties.Resources.vitri4;
                    else if (sothutu == 5)
                        bmpMarker = Properties.Resources.vitri5;
                    else if (sothutu == 6)
                        bmpMarker = Properties.Resources.vitri6;
                    else if (sothutu == 7)
                        bmpMarker = Properties.Resources.vitri7;
                    else if (sothutu == 8)
                        bmpMarker = Properties.Resources.vitri8;
                    else if (sothutu == 9)
                        bmpMarker = Properties.Resources.vitri9;
                    else if (sothutu == 10)
                        bmpMarker = Properties.Resources.vitri10;
                    else if (sothutu == 11)
                        bmpMarker = Properties.Resources.vitri11;
                    else if (sothutu == 12)
                        bmpMarker = Properties.Resources.vitri12;
                    else if (sothutu == 13)
                        bmpMarker = Properties.Resources.vitri13;
                    else if (sothutu == 14)
                        bmpMarker = Properties.Resources.vitri14;
                    else if (sothutu == 15)
                        bmpMarker = Properties.Resources.vitri15;
                    else if (sothutu == 16)
                        bmpMarker = Properties.Resources.vitri16;
                    else if (sothutu == 17)
                        bmpMarker = Properties.Resources.vitri17;
                    else if (sothutu == 18)
                        bmpMarker = Properties.Resources.vitri18;
                    else if (sothutu == 19)
                        bmpMarker = Properties.Resources.vitri19;
                    else if (sothutu == 20)
                        bmpMarker = Properties.Resources.vitri20;
                    else if (sothutu == 21)
                        bmpMarker = Properties.Resources.vitri21;
                    else if (sothutu == 22)
                        bmpMarker = Properties.Resources.vitri22;
                    else if (sothutu == 23)
                        bmpMarker = Properties.Resources.vitri23;
                    else if (sothutu == 24)
                        bmpMarker = Properties.Resources.vitri24;
                    else if (sothutu == 25)
                        bmpMarker = Properties.Resources.vitri25;
                    else if (sothutu == 26)
                        bmpMarker = Properties.Resources.vitri26;
                    else if (sothutu == 27)
                        bmpMarker = Properties.Resources.vitri27;
                    else if (sothutu == 28)
                        bmpMarker = Properties.Resources.vitri28;
                    else if (sothutu == 29)
                        bmpMarker = Properties.Resources.vitri29;
                    else if (sothutu == 30)
                        bmpMarker = Properties.Resources.vitri30;
                    else if (sothutu == 31)
                        bmpMarker = Properties.Resources.vitri31;
                    else if (sothutu == 32)
                        bmpMarker = Properties.Resources.vitri31;
                    else if (sothutu == 33)
                        bmpMarker = Properties.Resources.vitri32;
                    else if (sothutu == 34)
                        bmpMarker = Properties.Resources.vitri33;
                    else if (sothutu == 35)
                        bmpMarker = Properties.Resources.vitri34;
                }
                else if (count_TrungLap == 1)
                {
                    bmpMarker = Properties.Resources.vitri_zoom1;
                }
                else if (count_TrungLap == 2)
                {
                    bmpMarker = Properties.Resources.vitri_zoom2;
                }
                else if (count_TrungLap == 3)
                {
                    bmpMarker = Properties.Resources.vitri_zoom3;
                }
                else if (count_TrungLap == 4)
                {
                    bmpMarker = Properties.Resources.vitri_zoom4;
                }



                MarkerTooltipMode ToolTipMode = MarkerTooltipMode.OnMouseOver;
                //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");  
                if (sttCurrentCamSetActive != "" && sttCurrentCamSetActive == stt)
                {
                    ToolTipMode = MarkerTooltipMode.Always;
                    sttCurrentCamSetActive = "";
                }

                var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
                {
                    //ToolTipText = $"{tenCam}, \nVĩ độ: {pointToAdd.Lat}, \nKinh độ: {pointToAdd.Lng}, \nIP: {ipCam}"
                    ToolTipText = $"{tenCam}, \nTime: {ngayGio}, No: {stt}",
                    ToolTipMode = ToolTipMode

                };

                var toolTip = new GMapToolTip(marker)
                {
                    Fill = new SolidBrush(Color.DarkBlue),
                    Foreground = new SolidBrush(Color.White),
                    Offset = new Point(30, -30),
                    Stroke = new Pen(new SolidBrush(Color.Red))
                };
                //toolTip.Fill = new SolidBrush(Color.DarkBlue);
                //toolTip.Foreground = new SolidBrush(Color.White);
                //toolTip.Offset = new Point(30, 30);
                //toolTip.Stroke = new Pen(new SolidBrush(Color.Red));

                marker.ToolTip = toolTip;

                markers.Markers.Add(marker);
                if (count_TrungLap == 0)
                    listViTriHienThi_0.Add(marker);
                else if (count_TrungLap == 1)
                    listViTriHienThi_1.Add(marker);
                else if (count_TrungLap == 2)
                    listViTriHienThi_2.Add(marker);
                else if (count_TrungLap == 3)
                    listViTriHienThi_3.Add(marker);
                else if (count_TrungLap == 4)
                    listViTriHienThi_4.Add(marker);
                //map.Overlays.Add(markers);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }

        }

        private void AddMarker2_KichRow(PointLatLng pointToAdd, string stt, string ngayGio, string tenCam, int sothutu, bool isCamOnly = false)
        {
            try
            {

                //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");
                Bitmap bmpMarker = Properties.Resources.vitri;

                //check trung lap toa do
                if (sothutu == 1)
                    bmpMarker = Properties.Resources.vitri1;
                else if (sothutu == 2)
                    bmpMarker = Properties.Resources.vitri2;
                else if (sothutu == 3)
                    bmpMarker = Properties.Resources.vitri3;
                else if (sothutu == 4)
                    bmpMarker = Properties.Resources.vitri4;
                else if (sothutu == 5)
                    bmpMarker = Properties.Resources.vitri5;
                else if (sothutu == 6)
                    bmpMarker = Properties.Resources.vitri6;
                else if (sothutu == 7)
                    bmpMarker = Properties.Resources.vitri7;
                else if (sothutu == 8)
                    bmpMarker = Properties.Resources.vitri8;
                else if (sothutu == 9)
                    bmpMarker = Properties.Resources.vitri9;
                else if (sothutu == 10)
                    bmpMarker = Properties.Resources.vitri10;
                else if (sothutu == 11)
                    bmpMarker = Properties.Resources.vitri11;
                else if (sothutu == 12)
                    bmpMarker = Properties.Resources.vitri12;
                else if (sothutu == 13)
                    bmpMarker = Properties.Resources.vitri13;
                else if (sothutu == 14)
                    bmpMarker = Properties.Resources.vitri14;
                else if (sothutu == 15)
                    bmpMarker = Properties.Resources.vitri15;
                else if (sothutu == 16)
                    bmpMarker = Properties.Resources.vitri16;
                else if (sothutu == 17)
                    bmpMarker = Properties.Resources.vitri17;
                else if (sothutu == 18)
                    bmpMarker = Properties.Resources.vitri18;
                else if (sothutu == 19)
                    bmpMarker = Properties.Resources.vitri19;
                else if (sothutu == 20)
                    bmpMarker = Properties.Resources.vitri20;
                else if (sothutu == 21)
                    bmpMarker = Properties.Resources.vitri21;
                else if (sothutu == 22)
                    bmpMarker = Properties.Resources.vitri22;
                else if (sothutu == 23)
                    bmpMarker = Properties.Resources.vitri23;
                else if (sothutu == 24)
                    bmpMarker = Properties.Resources.vitri24;
                else if (sothutu == 25)
                    bmpMarker = Properties.Resources.vitri25;
                else if (sothutu == 26)
                    bmpMarker = Properties.Resources.vitri26;
                else if (sothutu == 27)
                    bmpMarker = Properties.Resources.vitri27;
                else if (sothutu == 28)
                    bmpMarker = Properties.Resources.vitri28;
                else if (sothutu == 29)
                    bmpMarker = Properties.Resources.vitri29;
                else if (sothutu == 30)
                    bmpMarker = Properties.Resources.vitri30;
                else if (sothutu == 31)
                    bmpMarker = Properties.Resources.vitri31;
                else if (sothutu == 32)
                    bmpMarker = Properties.Resources.vitri31;
                else if (sothutu == 33)
                    bmpMarker = Properties.Resources.vitri32;
                else if (sothutu == 34)
                    bmpMarker = Properties.Resources.vitri33;
                else if (sothutu == 35)
                    bmpMarker = Properties.Resources.vitri34;


                MarkerTooltipMode ToolTipMode = MarkerTooltipMode.OnMouseOver;
                //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");  
                if (sttCurrentCamSetActive != "" && sttCurrentCamSetActive == stt)
                {
                    ToolTipMode = MarkerTooltipMode.Always;
                    sttCurrentCamSetActive = "";
                }

                var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
                {
                    //ToolTipText = $"{tenCam}, \nVĩ độ: {pointToAdd.Lat}, \nKinh độ: {pointToAdd.Lng}, \nIP: {ipCam}"
                    ToolTipText = $"{tenCam}, \nTime: {ngayGio}, No: {stt}",
                    ToolTipMode = ToolTipMode

                };

                var toolTip = new GMapToolTip(marker)
                {
                    Fill = new SolidBrush(Color.DarkBlue),
                    Foreground = new SolidBrush(Color.White),
                    Offset = new Point(30, -30),
                    Stroke = new Pen(new SolidBrush(Color.Red))
                };
                //toolTip.Fill = new SolidBrush(Color.DarkBlue);
                //toolTip.Foreground = new SolidBrush(Color.White);
                //toolTip.Offset = new Point(30, 30);
                //toolTip.Stroke = new Pen(new SolidBrush(Color.Red));

                marker.ToolTip = toolTip;

                markers.Markers.Add(marker);
                //map.Overlays.Add(markers);
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
            }

        }

        private void map_OnMarkerDoubleClick(GMapMarker item, MouseEventArgs e)
        {
            try
            {

                //MessageBox.Show(item.ToolTipText);

                bool isCoDuLieu = false;
                for (int i = 0; i < listDoiTuongChonTrackings.Count; i++)
                {
                    //string tenCam = MainForm.configs.khaiBaoCameras[listDoiTuongChonTrackings[j].camerajsonIndex].tenCam;
                    string tenCam = listDoiTuongChonTrackings[i].vitri;
                    string ngayGio = listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss");

                    if (item.ToolTipText.Contains(tenCam) && item.ToolTipText.Contains(ngayGio))
                    {
                        if (listDoiTuongChonTrackings[i].loaiBaoCao == 0)
                        {
                            //ThongTinDoiTuongKhac frm = new ThongTinDoiTuongKhac();
                            //frm.IDEvent = listDoiTuongChonTrackings[i].idEvent;
                            //frm.dtEvent = listDoiTuongChonTrackings[i].ngaygio;
                            //frm.fileAnhAI = listDoiTuongChonTrackings[i].fileAnhGoc;
                            //frm.loaiBaoCao = listDoiTuongChonTrackings[i].loaiBaoCao;
                            //frm.ShowDialog();
                            ThongTinDoiTuongKhac frm = new ThongTinDoiTuongKhac();
                            frm.IDEvent = listDoiTuongChonTrackings[i].idEvent;
                            frm.dtEvent = listDoiTuongChonTrackings[i].ngaygio;
                            frm.fileAnhAI = listDoiTuongChonTrackings[i].fileAnhGoc;
                            frm.loaiBaoCao = listDoiTuongChonTrackings[i].loaiBaoCao;
                            frm.ShowDialog();
                        }
                        else if (listDoiTuongChonTrackings[i].loaiBaoCao == 1)
                        {
                            //if (listDoiTuongChonTrackings[i].tenbang == "tblEventVuViecTracking")
                            //{
                            //    ThongTinBienSo_VuViecTracking frm = new ThongTinBienSo_VuViecTracking();

                            //    frm.thongtin = listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss") + " " + listDoiTuongChonTrackings[i].vitri;
                            //    frm.loaiBaoCao = "bs";
                            //    frm.tenBang = listDoiTuongChonTrackings[i].tenbang;
                            //    frm.idElasticBienSo = listDoiTuongChonTrackings[i].idElasticBienSo;
                            //    frm.bienso = listDoiTuongChonTrackings[i].bienSo;
                            //    frm.vehicleImagePath = listDoiTuongChonTrackings[i].vehicleimagepath;
                            //    frm.ShowDialog();
                            //}
                            //else
                            //{
                            //    ThongTinBienSo frm = new ThongTinBienSo();

                            //    frm.thongtin = listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss") + " " + listDoiTuongChonTrackings[i].vitri;
                            //    frm.loaiBaoCao = "bs";
                            //    frm.tenBang = listDoiTuongChonTrackings[i].tenbang;
                            //    frm.idElasticBienSo = listDoiTuongChonTrackings[i].idElasticBienSo;
                            //    frm.bienso = listDoiTuongChonTrackings[i].bienSo;
                            //    frm.vehicleImagePath = listDoiTuongChonTrackings[i].vehicleimagepath;
                            //    frm.ShowDialog();
                            //}
                            ThongTinBienSo2 frm = new ThongTinBienSo2();

                            frm.thongtin = listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss") + " " + listDoiTuongChonTrackings[i].vitri;
                            frm.loaiBaoCao = "bs";
                            frm.tenBang = listDoiTuongChonTrackings[i].tenbang;
                            frm.idElasticBienSo = listDoiTuongChonTrackings[i].idElasticBienSo;
                            frm.bienso = listDoiTuongChonTrackings[i].bienSo;
                            frm.vehicleImagePath = listDoiTuongChonTrackings[i].vehicleimagepath;
                            frm.ShowDialog();
                        }
                        isCoDuLieu = true;
                        break;
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void Tracking()
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();
                if (listDoiTuongChonTrackings.Count > 0)
                {
                    List<PointLatLng>[] _points = new List<PointLatLng>[listDoiTuongChonTrackings.Count - 1];
                    PointLatLng[] _points_Tam = new PointLatLng[listDoiTuongChonTrackings.Count - 1];

                    for (int i = 0; i < listDoiTuongChonTrackings.Count; i++)
                    {
                        //MessageBox.Show(listDoiTuongChonTrackings[i].camerajsonIndex.ToString());
                        //KhaiBaoCamera khaiBaoCamera = MainForm.configs.khaiBaoCameras[listDoiTuongChonTrackings[i].camerajsonIndex];
                        PointLatLng point_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));

                        AddMarker2(point_, listDoiTuongChonTrackings[i].stt, listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss"), listDoiTuongChonTrackings[i].vitri, i + 1);
                        //_points.Add(point);
                        if (i > 0)
                        {
                            PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i - 1].vido), Convert.ToDouble(listDoiTuongChonTrackings[i - 1].kinhdo));
                            PointLatLng point2_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));

                            _points_Tam[i - 1] = new PointLatLng((point1_.Lat + point2_.Lat) / 2, (point1_.Lng + point2_.Lng) / 2);
                        }
                    }
                    markers.Markers.Clear();
                    if (listViTriHienThi_4.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_4.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_4[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_3.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_3.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_3[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_2.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_2.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_2[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_1.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_1.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_1[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    //hien de cac tao do khong trung lap len tren
                    if (listViTriHienThi_0.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_0.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_0[i];
                            markers.Markers.Add(gMarker);
                        }
                    }

                    var pen_muiten = new Pen(Color.DarkBlue, 5);
                    var pen2 = new Pen(Color.DarkBlue, 5);
                    //pen.EndCap = LineCap.Round;
                    pen_muiten.CustomStartCap = new AdjustableArrowCap(4, 7);
                    pen_muiten.EndCap = LineCap.Round;
                    pen2.EndCap = LineCap.Round;
                    //Pen p = new Pen(Color.Black, 10);
                    //pen.StartCap = LineCap.Round;
                    //pen.en = LineCap.ArrowAnchor;
                    //g.DrawLine(p, 30, 30, 80, 30);
                    //p.Dispose();

                    //ve khong co mui ten
                    for (int i = 0; i < _points_Tam.Length; i++)
                    {
                        List<PointLatLng> _points2 = new List<PointLatLng>();
                        PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));
                        PointLatLng point2_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i + 1].vido), Convert.ToDouble(listDoiTuongChonTrackings[i + 1].kinhdo));

                        _points2.Add(point1_);
                        _points2.Add(point2_);

                        var polygon2 = new GMapPolygon(_points2, "My Area" + i)
                        {
                            Stroke = pen2
                        };
                        var polygons2 = new GMapOverlay("polygons");
                        polygons2.Polygons.Add(polygon2);
                        map.Overlays.Add(polygons2);
                    }

                    //ve co mui ten
                    for (int i = 0; i < _points_Tam.Length; i++)
                    {
                        List<PointLatLng> _points2 = new List<PointLatLng>();
                        PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));
                        PointLatLng point2_ = _points_Tam[i];

                        _points2.Add(point1_);
                        _points2.Add(point2_);

                        var polygon2 = new GMapPolygon(_points2, "My Area_" + i)
                        {
                            Stroke = pen_muiten
                        };
                        var polygons2 = new GMapOverlay("polygons");
                        polygons2.Polygons.Add(polygon2);
                        map.Overlays.Add(polygons2);
                    }

                    map.Overlays.Add(markers);
                    if (listDoiTuongChonTrackings.Count - count_TrungLap + 1 >= 3)
                    {
                        try
                        {
                            map.ZoomAndCenterMarkers("markers");

                        }
                        catch (Exception ex)
                        {

                        }
                    }

                    RefreshMap();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void Tracking2(PointLatLng point_last, int stt)
        {
            try
            {
                map.Overlays.Clear();
                markers.Clear();

                if (listDoiTuongChonTrackings.Count > 0)
                {

                    PointLatLng[] _points_Tam = new PointLatLng[listDoiTuongChonTrackings.Count - 1];
                    for (int i = 0; i < listDoiTuongChonTrackings.Count; i++)
                    {
                        //MessageBox.Show(listDoiTuongChonTrackings[i].camerajsonIndex.ToString());
                        //KhaiBaoCamera khaiBaoCamera = MainForm.configs.khaiBaoCameras[listDoiTuongChonTrackings[i].camerajsonIndex];
                        PointLatLng point = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));

                        AddMarker2(point, listDoiTuongChonTrackings[i].stt, listDoiTuongChonTrackings[i].ngaygio.ToString("dd/MM/yyyy HH:mm:ss"), listDoiTuongChonTrackings[i].vitri, i + 1);

                        if (i > 0)
                        {
                            PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i - 1].vido), Convert.ToDouble(listDoiTuongChonTrackings[i - 1].kinhdo));
                            PointLatLng point2_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));

                            _points_Tam[i - 1] = new PointLatLng((point1_.Lat + point2_.Lat) / 2, (point1_.Lng + point2_.Lng) / 2);
                        }
                    }
                    markers.Markers.Clear();
                    if (listViTriHienThi_4.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_4.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_4[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_3.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_3.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_3[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_2.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_2.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_2[i];
                            markers.Markers.Add(gMarker);
                        }
                    }
                    if (listViTriHienThi_1.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_1.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_1[i];
                            markers.Markers.Add(gMarker);
                        }
                    }

                    //hien de cac tao do khong trung lap len tren
                    if (listViTriHienThi_0.Count > 0)
                    {
                        for (int i = 0; i < listViTriHienThi_0.Count; i++)
                        {
                            GMarkerGoogle gMarker = listViTriHienThi_0[i];
                            markers.Markers.Add(gMarker);
                        }
                    }

                    AddMarker2_KichRow(point_last, listDoiTuongChonTrackings[stt - 1].stt, listDoiTuongChonTrackings[stt - 1].ngaygio.ToString("dd/MM/yyyy HH:mm:ss"), listDoiTuongChonTrackings[stt - 1].vitri, stt);

                    #region ve mui ten
                    var pen_muiten = new Pen(Color.DarkBlue, 5);
                    var pen2 = new Pen(Color.DarkBlue, 5);
                    //pen.EndCap = LineCap.Round;
                    pen_muiten.CustomStartCap = new AdjustableArrowCap(4, 7);
                    pen_muiten.EndCap = LineCap.Round;
                    pen2.EndCap = LineCap.Round;
                    //Pen p = new Pen(Color.Black, 10);
                    //pen.StartCap = LineCap.Round;
                    //pen.en = LineCap.ArrowAnchor;
                    //g.DrawLine(p, 30, 30, 80, 30);
                    //p.Dispose();

                    //ve khong co mui ten
                    for (int i = 0; i < _points_Tam.Length; i++)
                    {
                        List<PointLatLng> _points2 = new List<PointLatLng>();
                        PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));
                        PointLatLng point2_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i + 1].vido), Convert.ToDouble(listDoiTuongChonTrackings[i + 1].kinhdo));

                        _points2.Add(point1_);
                        _points2.Add(point2_);

                        var polygon2 = new GMapPolygon(_points2, "My Area" + i)
                        {
                            Stroke = pen2
                        };
                        var polygons2 = new GMapOverlay("polygons");
                        polygons2.Polygons.Add(polygon2);
                        map.Overlays.Add(polygons2);
                    }

                    //ve co mui ten
                    for (int i = 0; i < _points_Tam.Length; i++)
                    {
                        List<PointLatLng> _points2 = new List<PointLatLng>();
                        PointLatLng point1_ = new PointLatLng(Convert.ToDouble(listDoiTuongChonTrackings[i].vido), Convert.ToDouble(listDoiTuongChonTrackings[i].kinhdo));
                        PointLatLng point2_ = _points_Tam[i];

                        _points2.Add(point1_);
                        _points2.Add(point2_);

                        var polygon2 = new GMapPolygon(_points2, "My Area_" + i)
                        {
                            Stroke = pen_muiten
                        };
                        var polygons2 = new GMapOverlay("polygons");
                        polygons2.Polygons.Add(polygon2);
                        map.Overlays.Add(polygons2);
                    }
                    #endregion

                    map.Overlays.Add(markers);


                    RefreshMap();
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show(ex.ToString());
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void chkHienDSCam_CheckedChanged(object sender, EventArgs e)
        {
            btnHienChonTracking_Click(null, null);
        }
    }
}
