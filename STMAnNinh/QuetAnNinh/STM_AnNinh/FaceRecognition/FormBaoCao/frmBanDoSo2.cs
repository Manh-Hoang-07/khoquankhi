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
using System.Globalization;
using System.Diagnostics;
using System.Security;
using System.Collections;
using System.Threading;
using SilverSea.Databases;
using SilverSea.Untilities;
using Newtonsoft.Json;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsForms;
using GMap.NET.WindowsForms.Markers;
using Microsoft.VisualBasic;
using Nest;
using STM_AnNinh.ViewCamera;
using SilverSea.Video.Tools;
using frmViewCamera = STM_AnNinh.ViewCamera.frmViewCamera;

namespace STM_AnNinh
{
    public partial class frmBanDoSo2 : Form
    {
        public frmBanDoSo2()
        {
            InitializeComponent();
        }

        private List<DoiTuongChonTracking> listDoiTuongChonTrackings = new List<DoiTuongChonTracking>();
        public List<DoiTuongChonTracking> ListDoiTuongChonTrackings
        {
            get { return listDoiTuongChonTrackings; }
            set { listDoiTuongChonTrackings = value; }
        }

        private void FullScreen()
        {
            // save window position
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
        }

        public bool isFullScreen = true;
        List<ThongTinDiemGSTheoCam> diemGiamSats_AN = new List<ThongTinDiemGSTheoCam>();
        List<ThongTinDiemGSTheoCam> diemGiamSats_GT = new List<ThongTinDiemGSTheoCam>();

        List<int> listIDHuyenTPs = new List<int>();
        private void frmEventList_Load(object sender, EventArgs e)
        {
            try
            {
                //if (isFullScreen)
                //    FullScreen();

                DatLaiLayoutGiaoDien();

                map.MinZoom = 5;//Minimum Zoom
                map.MaxZoom = 100;//Maximum Zoom
                map.Zoom = 13;

                GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
                GMaps.Instance.Mode = AccessMode.ServerAndCache;
                map.CacheLocation = @"cache";
                map.DragButton = MouseButtons.Left;
                map.MapProvider = GMapProviders.GoogleMap;
                map.ShowCenter = false;

                //map.SetPositionByKeywords("Soctrang, Vietnam");

                map.Position = new PointLatLng(21.0444333, 105.7506392);

                MainForm.configs.LoadDiemGiamSat_AnNinh(ref diemGiamSats_AN);
                MainForm.configs.LoadDiemGiamSat_BienSo(ref diemGiamSats_GT);

                cbxQuanHuyen.SelectedIndex = 0;
                cbxViTriCam.Visible = true;
                cbxViTriCam.SelectedIndex = 0;
                hienViTri(0);

                timer1.Start();

                LoadCanhBaoKhuonMat();
                DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
                Int64 countBS_CanhBao = 0;
                LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);

                //lay thong tin ten Quan Huyen
                string command = "select * from tblSite order by id";
                DataTable dt = MainForm.configs.databaseConnection_Cam.GetTable(command);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];
                        cbxQuanHuyen.Items.Add(dtr["Name"].ToString());
                        listIDHuyenTPs.Add(Convert.ToInt32(dtr["ID"].ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }
        public void LoadCanhBaoKhuonMat()
        {
            try
            {
                string tenBang = "tblEvent_" + DateTime.Now.ToString("yyyy_MM");
                DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);

                //string command = "select top(20) * from " + tenBang + " where EventDateTime >= '" + dateFrom_.AddDays(-1) + "' and IsDoiChieuThanhCong = '1' order by id desc";
                string command = "select top(20) * from " + tenBang + " where EventDateTime >= '" + dateFrom_ + "' and IsDoiChieuThanhCong = '1' order by id desc";

                DataTable dt = MainForm.configs.databaseConnection.GetTable(command);
                if (dt != null && dt.Rows.Count > 0)
                {
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        DataRow dtr = dt.Rows[i];

                        KetQuaObjectAI chiTietKhuonMat = new KetQuaObjectAI();
                        chiTietKhuonMat.LoaiBaoCao = "khuon_mat";
                        chiTietKhuonMat.IndexCam = Convert.ToInt32(dtr["indexCamera"].ToString());
                        chiTietKhuonMat.TenCam = dtr["TenCam"].ToString();

                        chiTietKhuonMat.EventDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
                        chiTietKhuonMat.IsDoiChieuOK = Convert.ToBoolean(dtr["IsDoiChieuThanhCong"].ToString());
                        chiTietKhuonMat.IdEvent = Convert.ToInt64(dtr["ID"].ToString());

                        chiTietKhuonMat.TenDoiTuong = dtr["TenNhanVien"].ToString();
                        chiTietKhuonMat.IdDoiTuong = Convert.ToInt32(dtr["IDNhanVien"].ToString());

                        chiTietKhuonMat.PhongBan = dtr["PhongBan"].ToString();
                        chiTietKhuonMat.ChucVu = dtr["ChucVu"].ToString();

                        chiTietKhuonMat.NamSinh = dtr["NamSinh"].ToString();
                        chiTietKhuonMat.VuViec = dtr["VuViec"].ToString();
                        chiTietKhuonMat.BietDanh = dtr["BietDanh"].ToString();
                        chiTietKhuonMat.DoViCanCanhBao = dtr["DonViCanCanhBao"].ToString();
                        chiTietKhuonMat.DiaChi = dtr["DiaChi"].ToString(); ;
                        chiTietKhuonMat.Nhom = "";
                        chiTietKhuonMat.GhiChu = dtr["GhiChu"].ToString();

                        string ipMayXL = dtr["IPMayXuLy"].ToString();
                        bool isLocal = ipMayXL == MainForm.configs.ipMayTinh;
                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg0.jpgKM.jpg
                        //080915_674_Cam2_View100ID_94_94_1BBAI.jpg1.jpgDacDiemAI

                        if (isLocal)
                        {
                            chiTietKhuonMat.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();
                            chiTietKhuonMat.FileAnh = dtr["FileAnh"].ToString();

                            chiTietKhuonMat.PathImageAIObj = dtr["FileAnh"].ToString();
                            chiTietKhuonMat.PathImageToanCanh = dtr["FileAnhGoc"].ToString();
                            chiTietKhuonMat.PathImageToanCanhVeHinh = dtr["FileAnh"].ToString() + ".VeHinhKM.jpg";
                            chiTietKhuonMat.PathAIDacTinhKM = dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI");
                        }
                        else
                        {
                            //chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), dtr["IPMayXuLy"].ToString());
                            chiTietKhuonMat.FileAnhTrungKhop = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhTrungKhop"].ToString(), Configuration.IPMayChu);

                            chiTietKhuonMat.FileAnh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), ipMayXL);
                            chiTietKhuonMat.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString(), ipMayXL);
                            chiTietKhuonMat.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnhGoc"].ToString(), ipMayXL);
                            chiTietKhuonMat.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString() + ".VeHinhKM.jpg", ipMayXL);
                            chiTietKhuonMat.PathAIDacTinhKM = MainForm.configs.ConvertPathImageToNetworkLink(dtr["FileAnh"].ToString().Replace("KM.jpg", "DacDiemAI"), ipMayXL);

                        }



                        chiTietKhuonMat.FaceRecX = Convert.ToInt32(dtr["FaceRecX"].ToString());
                        chiTietKhuonMat.FaceRecY = Convert.ToInt32(dtr["FaceRecY"].ToString());
                        chiTietKhuonMat.FaceRecWidth = Convert.ToInt32(dtr["FaceRecWidth"].ToString());
                        chiTietKhuonMat.FaceRecHeight = Convert.ToInt32(dtr["FaceRecHeight"].ToString());
                        chiTietKhuonMat.ListFaceRecs = dtr["ListRec"].ToString();

                        chiTietKhuonMat.MaKhongMoCua = dtr["MaKhongMoCua"].ToString();

                        if (dtr["IsMoCua"].ToString() != "")
                        {
                            chiTietKhuonMat.IsMoCua = Convert.ToBoolean(dtr["IsMoCua"].ToString());
                        }

                        chiTietKhuonMat.GioiTinh = dtr["GioiTinh"].ToString();
                        chiTietKhuonMat.Tuoi = Convert.ToInt32(dtr["Tuoi"].ToString());
                        chiTietKhuonMat.CamXuc = dtr["CamXuc"].ToString();
                        chiTietKhuonMat.KhauTrang = dtr["KhauTrang"].ToString();
                        chiTietKhuonMat.DeoKinh = dtr["DeoKinh"].ToString();
                        chiTietKhuonMat.RauRia = dtr["RauRia"].ToString();

                        chiTietKhuonMat.IpMayXuLy = dtr["IPMayXuLy"].ToString();

                        chiTietKhuonMat.RecBienSo = new Rectangle(chiTietKhuonMat.FaceRecX, chiTietKhuonMat.FaceRecY, chiTietKhuonMat.FaceRecWidth, chiTietKhuonMat.FaceRecHeight);
                        chiTietKhuonMat.KinhDo = dtr["KinhDo"].ToString();
                        chiTietKhuonMat.ViDo = dtr["ViDo"].ToString();
                        panelKhuonMat2Anh faceInfoPanel = new panelKhuonMat2Anh();
                        faceInfoPanel.ObjectKM = chiTietKhuonMat;

                        flpKMCanhBao.Controls.Add(faceInfoPanel);
                        flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfoPanel, 0));
                    }
                }
            }
            catch (Exception ex)
            {

                Configuration.logger.Error(ex.ToString());
            }
        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {
                //DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);


                string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM");

                ISearchResponse<BienSoLuuES> response = null;

                response = MainForm.configs.clientES.Search<BienSoLuuES>(s => s
                .Index(tenBang) //or specify index via settings.DefaultIndex("mytweetindex");
                .TrackTotalHits(true)
                .From(0)
                .Size(20)
                .Query(q => q
                    .Bool(b => b
                        .Must(mu => mu
                            .Match(m => m
                                .Field(f => f.IsDoiChieuThanhCong)
                                .Query("true")
                            )
                            )
                        )
                    )
                    .Sort(srt => srt
                        .Descending(p => p.EventDateTime)
                    )
                    );

                if (response.IsValid && response.Total > 0)
                {
                    countBS_CanhBao = response.Total;

                    foreach (IHit<BienSoLuuES2> item in response.Hits)
                    {
                        KetQuaObjectAI chiTietBienSo = new KetQuaObjectAI();

                        chiTietBienSo.IndexCam = item.Source.CamID;
                        chiTietBienSo.TenCam = item.Source.ViTri;
                        chiTietBienSo.KinhDo = item.Source.KinhDo.ToString();
                        chiTietBienSo.ViDo = item.Source.ViDo.ToString();
                        chiTietBienSo.idElasticBienSo = item.Id;
                        chiTietBienSo.BienSo = item.Source.PlateNumber;
                        chiTietBienSo.EventDateTime = item.Source.EventDateTime;
                        chiTietBienSo.IsDoiChieuOK = item.Source.IsDoiChieuThanhCong;
                        chiTietBienSo.TenDoiTuong = item.Source.PlateNumber;
                        if (item.Source.HoTenDoiTuong != "")
                        {
                            chiTietBienSo.TenDoiTuong = item.Source.HoTenDoiTuong;
                        }

                        chiTietBienSo.FileAnhTrungKhop = "";
                        chiTietBienSo.IdDoiTuong = item.Source.IDDoiTuong;
                        chiTietBienSo.FileAnh = "";

                        bool isLocal = item.Source.IPMay == MainForm.configs.ipMayTinh;

                        if (isLocal)
                        {
                            chiTietBienSo.PathImageAIObj = item.Source.PathImageBienSo;
                            chiTietBienSo.PathImagePhuongTien = item.Source.PathImagePhuongTien;
                            chiTietBienSo.PathImageToanCanh = item.Source.PathImageToanCanh;
                            chiTietBienSo.PathImageToanCanhVeHinh = item.Source.PathImageToanCanhVeHinh;
                        }
                        else
                        {
                            chiTietBienSo.PathImageAIObj = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageBienSo, item.Source.IPMay);
                            chiTietBienSo.PathImagePhuongTien = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImagePhuongTien, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanh, item.Source.IPMay);
                            chiTietBienSo.PathImageToanCanhVeHinh = MainForm.configs.ConvertPathImageToNetworkLink(item.Source.PathImageToanCanhVeHinh, item.Source.IPMay);
                        }


                        chiTietBienSo.MauBien = item.Source.MauBien;
                        chiTietBienSo.MauXe = item.Source.MauXe;
                        chiTietBienSo.LoaiXe = item.Source.VehicleType;

                        //chiTietBienSo.chiTietJsonBienSoAI = item.Source.chiTietJsonBienSoAI;
                        chiTietBienSo.IsMoCua = false;// kiểm tra đối tượng không có trong danh sách cảnh báo theo nhóm
                        chiTietBienSo.DonViTruyTim = item.Source.DonVi;
                        chiTietBienSo.GhiChuBienSoDen = item.Source.GhiChuDoiTuong;

                        if (item.Source.RecPhuongTien.Length > 6 && item.Source.RecPhuongTien.Contains(";"))
                        {
                            string[] recLoaiXe_split = item.Source.RecPhuongTien.Split(';');
                            int rec_x = 0; int rec_y = 0; int rec_w = 0; int rec_h = 0;
                            int.TryParse(recLoaiXe_split[0], out rec_x);
                            int.TryParse(recLoaiXe_split[1], out rec_y);
                            int.TryParse(recLoaiXe_split[2], out rec_w);
                            int.TryParse(recLoaiXe_split[3], out rec_h);
                            chiTietBienSo.RecPhuongTien = new Rectangle(rec_x, rec_y, rec_w, rec_h);

                        }

                        panelBienSo ucBienSoCB = new panelBienSo();
                        ucBienSoCB.ObjectBS = chiTietBienSo;

                        flpBSCanhBao.Controls.Add(ucBienSoCB);
                        flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(ucBienSoCB, 0));
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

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

        //private void AddMarker(PointLatLng pointToAdd, string ipCam, string tenCam, GMarkerGoogleType markerType = GMarkerGoogleType.arrow)
        int idCurrentCamSetActive = -1;
        private void AddMarker(PointLatLng pointToAdd, string idCam, string tenCam, Bitmap bmpMarker, string loaiCam)
        {
            MarkerTooltipMode ToolTipMode = MarkerTooltipMode.OnMouseOver;
            //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");  
            if (idCurrentCamSetActive > -1 && idCurrentCamSetActive.ToString() == idCam)
            {
                ToolTipMode = MarkerTooltipMode.Always;
                idCurrentCamSetActive = -1;
            }
            var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
            {
                ToolTipText = $"{tenCam}, \n{loaiCam}, ID: {idCam}",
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

        private void hienViTri(int loaiHienThi)//0: tat ca, 1:an ninh, 2:giao thong
        {
            try
            {

                bool isZoomAndCenter = true;
                if (idCurrentCamSetActive > -1)
                {
                    isZoomAndCenter = false;
                }

                map.Overlays.Clear();
                markers.Clear();
                if (loaiHienThi == 0 || loaiHienThi == 1)
                {
                    for (int i = 0; i < diemGiamSats_AN.Count; i++)
                    {
                        if (diemGiamSats_AN[i].ViDo != "" && diemGiamSats_AN[i].KinhDo != "")
                        {
                            Bitmap bmp = Properties.Resources.blue;

                            double vido = Convert.ToDouble(diemGiamSats_AN[i].ViDo);
                            double kinhDo = Convert.ToDouble(diemGiamSats_AN[i].KinhDo);
                            PointLatLng point = new PointLatLng(vido, kinhDo);

                            AddMarker(point, diemGiamSats_AN[i].Chanel.ToString(), diemGiamSats_AN[i].TenCam, bmp, "Cam an ninh");
                        }
                    }
                }
                if (loaiHienThi == 0 || loaiHienThi == 2)
                {
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        if (diemGiamSats_GT[i].ViDo != "" && diemGiamSats_GT[i].KinhDo != "")
                        {
                            Bitmap bmp = Properties.Resources.camred;

                            double vido = Convert.ToDouble(diemGiamSats_GT[i].ViDo);
                            double kinhDo = Convert.ToDouble(diemGiamSats_GT[i].KinhDo);
                            PointLatLng point = new PointLatLng(vido, kinhDo);

                            AddMarker(point, diemGiamSats_GT[i].Chanel.ToString(), diemGiamSats_GT[i].TenCam, bmp, "Cam biển số");
                        }
                    }
                }
                map.Overlays.Add(markers);
                //if (isZoomAndCenter)
                //    map.ZoomAndCenterMarkers("markers");
                RefreshMap();
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void map_OnMarkerDoubleClick(GMapMarker item, MouseEventArgs e)
        {
            try
            {
                int indexID = item.ToolTipText.IndexOf("ID:");
                string idcamstring = item.ToolTipText.Substring(indexID + 4);
                if (item.ToolTipText.Contains("Cam an ninh"))
                {
                    string ipMayVMS = "";
                    string tenCam = "";
                    for (int i = 0; i < diemGiamSats_AN.Count; i++)
                    {
                        if (idcamstring == diemGiamSats_AN[i].Chanel.ToString())
                        {
                            ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                            tenCam = diemGiamSats_AN[i].TenCam;
                            break;
                        }
                    }
                    //rtsp://14.224.201.140:8554/view100/cam13
                    //MessageBox.Show("cam an ninh");
                    string rtsp = "rtsp://" + MainForm.configs.currentUser.Login + ":" + MainForm.configs.currentUser.Password + "@" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frmViewCamera frm = new frmViewCamera(rtsp, tenCam);
                    StaticPool.SaveToLogFile(rtsp);
                    frm.ShowDialog();
                }
                else
                {
                    //MessageBox.Show("cam giao thong");
                    string ipMayVMS = "";
                    string tenCam = "";
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        if (idcamstring == diemGiamSats_GT[i].Chanel.ToString())
                        {
                            ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                            tenCam = diemGiamSats_GT[i].TenCam;
                            break;
                        }
                    }
                    //MessageBox.Show("cam an ninh");
                    string rtsp = "rtsp://" + MainForm.configs.currentUser.Login + ":" + MainForm.configs.currentUser.Password + "@" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frmViewCamera frm = new frmViewCamera(rtsp, tenCam);
                    StaticPool.SaveToLogFile(rtsp);
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        private void btnHienBanDo_Click(object sender, EventArgs e)
        {
            hienViTri(cbxViTriCam.SelectedIndex);
        }

        private void map_OnMapDrag()
        {

        }
        //RectLatLng SelectedArea;
        //PointLatLng _selectionStart;
        //PointLatLng _selectionEnd;
        private void map_MouseDown(object sender, MouseEventArgs e)
        {
            //SelectedArea = RectLatLng.Empty;
            //_selectionEnd = PointLatLng.Empty;
            //_selectionStart = map.FromLocalToLatLng(e.X, e.Y);
        }

        private void map_MouseUp(object sender, MouseEventArgs e)
        {
            //string text = "lat " + map.SelectedArea.Lat.ToString() + " lng " + map.SelectedArea.Lng.ToString() + " widthLng " + map.SelectedArea.WidthLng.ToString() + " heightLat " + map.SelectedArea.HeightLat.ToString();
            //MessageBox.Show(text);
            if (map.SelectedArea.WidthLng > 0 && map.SelectedArea.HeightLat > 0)
            {
                List<ObjectCamera> listObjectCameras = new List<ObjectCamera>();

                foreach (GMapMarker item in markers.Markers)
                {
                    if (map.SelectedArea.Contains(item.Position))
                    {
                        try
                        {
                            int indexID = item.ToolTipText.IndexOf("ID:");
                            string idcamstring = item.ToolTipText.Substring(indexID + 4);

                            if (item.ToolTipText.Contains("Cam an ninh"))
                            {
                                string ipMayVMS = "";
                                string tenCam = "";
                                for (int i = 0; i < diemGiamSats_AN.Count; i++)
                                {
                                    if (idcamstring == diemGiamSats_AN[i].Chanel.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                                        tenCam = diemGiamSats_AN[i].TenCam;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + MainForm.configs.currentUser.Login + ":" + MainForm.configs.currentUser.Password + "@" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                                //Configuration.logger.Information(ob.linkRTSP);
                                listObjectCameras.Add(ob);
                            }
                            else
                            {
                                //MessageBox.Show("cam giao thong");
                                string ipMayVMS = "";
                                string tenCam = "";
                                for (int i = 0; i < diemGiamSats_GT.Count; i++)
                                {
                                    if (idcamstring == diemGiamSats_GT[i].Chanel.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                                        tenCam = diemGiamSats_GT[i].TenCam;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + MainForm.configs.currentUser.Login + ":" + MainForm.configs.currentUser.Password + "@" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                                //Configuration.logger.Information(ob.linkRTSP);
                                listObjectCameras.Add(ob);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                        }
                    }
                }

                if (listObjectCameras.Count > 0)
                {
                    if (listObjectCameras.Count == 1)
                    {
                        frmViewCamera frm = new frmViewCamera(listObjectCameras[0].linkRTSP, listObjectCameras[0].tenCam);
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 4)
                    {
                        frmViewCamera4 frm = new frmViewCamera4();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 9)
                    {
                        frmViewCamera9 frm = new frmViewCamera9();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                    else if (listObjectCameras.Count <= 16)
                    {
                        frmViewCamera16 frm = new frmViewCamera16();
                        frm.listObjectCameras = listObjectCameras;
                        frm.ShowDialog();
                    }
                }
            }

            map.SelectedArea = new RectLatLng();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (chkIsChonNhieuCam.Checked)
                map.DragButton = MouseButtons.Right;
            else
                map.DragButton = MouseButtons.Left;

            map.SelectedArea = new RectLatLng();
        }

        private void cbxLoaiHienThi_SelectedIndexChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDienCanhBao();
        }
        private void DatLaiLayoutGiaoDienCanhBao()
        {
            try
            {
                TableLayoutColumnStyleCollection styles1 = tableLayoutPanelCanhBao.ColumnStyles;
                ColumnStyle styleKhuonMat = styles1[0];
                //camera
                styleKhuonMat.Width = 37;
                ColumnStyle styleBienSo = styles1[1];
                //bienso
                styleBienSo.Width = 37;
                ColumnStyle styleAnNinh = styles1[2];
                //an ninh
                styleAnNinh.Width = 26;
                if (cbxLoaiHienThi.SelectedIndex == 0)
                {
                    //km + an
                    styleKhuonMat.Width = 33;
                    styleBienSo.Width = 33;
                    styleAnNinh.Width = 34;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 1)
                {
                    //km + bs
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 0;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 2)
                {
                    //km + an
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 50;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 3)
                {
                    //bs + an
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 50;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 4)
                {
                    styleKhuonMat.Width = 100;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 0;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 5)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 100;
                    styleAnNinh.Width = 0;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 6)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 100;
                }

            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }
        private void DatLaiLayoutGiaoDien()
        {
            try
            {
                TableLayoutRowStyleCollection styles1 = tableLayoutPanel1.RowStyles;
                RowStyle styleBanDoSo = styles1[0];
                styleBanDoSo.Height = 100;
                RowStyle styleCanhBao = styles1[1];
                styleCanhBao.Height = 0;

                if (chkHienCanhBao.Checked)
                {
                    styleBanDoSo.Height = 75;
                    styleCanhBao.Height = 25;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                else
                {
                    styleBanDoSo.Height = 100;
                    styleCanhBao.Height = 0;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }

        }

        private void chkHienCanhBao_CheckedChanged(object sender, EventArgs e)
        {
            DatLaiLayoutGiaoDien();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            //if (!HienThiBSWorker.IsBusy)
            //    HienThiBSWorker.RunWorkerAsync();
            //if (!HienThiKMWorker.IsBusy)
            //    HienThiKMWorker.RunWorkerAsync();
            //if (!HienThiANWorker.IsBusy)
            //    HienThiANWorker.RunWorkerAsync();
        }

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
            }
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
            }
        }

        private void cbxViTriCam_SelectedIndexChanged(object sender, EventArgs e)
        {
            HienThiTenCam();
            btnHienBanDo_Click(null, null);
        }

        private void HienThiTenCam()
        {
            try
            {
                string tenCamTimKiem = txtTenCam.Text.ToLower();
                dataGridView1.Rows.Clear();
                //hien danh sach ten cam
                if (cbxViTriCam.SelectedIndex == 0 || cbxViTriCam.SelectedIndex == 1)
                {
                    for (int i = 0; i < diemGiamSats_AN.Count; i++)
                    {
                        if (i > 7)
                            break;

                        bool isTiepTuc = false;
                        if (tenCamTimKiem == "" || diemGiamSats_AN[i].TenCam.ToLower().Contains(tenCamTimKiem))
                        {
                            if (cbxQuanHuyen.SelectedIndex == 0)
                                isTiepTuc = true;
                            else
                            {
                                int idQuanHuyen = listIDHuyenTPs[cbxQuanHuyen.SelectedIndex - 1];
                                //check camID ở trong quận huyện tìm kiếm
                                string command = "select ID from vwCamera where ID = " + diemGiamSats_AN[i].Chanel + " and SiteID = " + idQuanHuyen;
                                object ob = MainForm.configs.databaseConnection_Cam.GetValue(command);
                                if (ob != null && ob.ToString() != "")
                                    isTiepTuc = true;
                            }
                        }
                        if (isTiepTuc)
                            dataGridView1.Rows.Add((dataGridView1.RowCount + 1).ToString(), diemGiamSats_AN[i].Chanel, diemGiamSats_AN[i].TenCam, "An ninh", diemGiamSats_AN[i].KinhDo, diemGiamSats_AN[i].ViDo);
                    }
                }
                if (cbxViTriCam.SelectedIndex == 0 || cbxViTriCam.SelectedIndex == 2)
                {
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        bool isTiepTuc = false;
                        if (tenCamTimKiem == "" || diemGiamSats_GT[i].TenCam.ToLower().Contains(tenCamTimKiem))
                        {
                            if (cbxQuanHuyen.SelectedIndex == 0)
                                isTiepTuc = true;
                            else
                            {
                                int idQuanHuyen = listIDHuyenTPs[cbxQuanHuyen.SelectedIndex - 1];
                                //check camID ở trong quận huyện tìm kiếm
                                string command = "select ID from vwCamera where ID = " + diemGiamSats_GT[i].Chanel + " and SiteID = " + idQuanHuyen;
                                object ob = MainForm.configs.databaseConnection_Cam.GetValue(command);
                                if (ob != null && ob.ToString() != "")
                                    isTiepTuc = true;
                            }
                        }
                        if (isTiepTuc)
                            dataGridView1.Rows.Add((dataGridView1.RowCount + 1).ToString(), diemGiamSats_GT[i].Chanel, diemGiamSats_GT[i].TenCam, "Giao thông", diemGiamSats_GT[i].KinhDo, diemGiamSats_GT[i].ViDo);
                    }
                }
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void chkHienDSCamera_CheckedChanged(object sender, EventArgs e)
        {
            panelCamera.Visible = !panelCamera.Visible;
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                idCurrentCamSetActive = Convert.ToInt32(dataGridView1.CurrentRow.Cells["IDColumn"].Value.ToString());
                btnHienBanDo_Click(null, null);

                double vido = Convert.ToDouble(dataGridView1.CurrentRow.Cells["ViDoColumn"].Value.ToString());
                double kinhDo = Convert.ToDouble(dataGridView1.CurrentRow.Cells["KinhDoColumn"].Value.ToString());
                PointLatLng point = new PointLatLng(vido, kinhDo);

                map.Position = point;
            }
            catch (Exception ex)
            {
                Configuration.logger.Error(ex.ToString());
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            HienThiTenCam();
        }

        // if a key press
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            const int WM_KEYDOWN = 0x100;
            const int WM_SYSKEYDOWN = 0x104;


            if ((msg.Msg == WM_KEYDOWN) || (msg.Msg == WM_SYSKEYDOWN))
            {
                switch (keyData)
                {
                    case Keys.Enter:
                        btnTim_Click(null, null);
                        //if (lastThayDoiBienSo.AddSeconds(20) > DateTime.Now)
                        //{
                        //    btnRunReport_Click(null, null);
                        //}
                        //else
                        //{
                        //    if (btnSave.Enabled)
                        //    {
                        //        btnSave_Click(null, null);
                        //    }
                        //}
                        break;
                }
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void cbxQuanHuyen_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnTim_Click(null, null);
        }
    }
}
