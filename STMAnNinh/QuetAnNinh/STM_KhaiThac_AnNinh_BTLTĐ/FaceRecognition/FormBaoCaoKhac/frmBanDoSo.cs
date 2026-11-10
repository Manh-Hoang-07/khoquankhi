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

namespace STM_KhaiThac_AnNinh
{
    public partial class frmBanDoSo : Form
    {
        public frmBanDoSo()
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
            //Win32.SetWinFullScreen(this.Handle, 0, 0);

        }
        public bool isFullScreen = true;
        DiemGiamSatCollection diemGiamSats_AN = new DiemGiamSatCollection();
        DiemGiamSatCollection diemGiamSats_GT = new DiemGiamSatCollection();

        private void frmEventList_Load(object sender, EventArgs e)
        {
            if (isFullScreen)
                FullScreen();

            DatLaiLayoutGiaoDien();

            map.MinZoom = 5;//Minimum Zoom
            map.MaxZoom = 100;//Maximum Zoom
            map.Zoom = 12;


            GMapProviders.GoogleMap.ApiKey = @"AIzaSyBCUP74RlosyRb1fwtY3o6taoY7sUFaPs8";
            GMaps.Instance.Mode = AccessMode.ServerAndCache;
            map.CacheLocation = @"cache";
            map.DragButton = MouseButtons.Left;
            map.MapProvider = GMapProviders.GoogleMap;
            map.ShowCenter = false;
            
            map.SetPositionByKeywords("Bacgiang, Vietnam");

            MainForm.configs.LoadDiemGiamSat_AnNinh(ref diemGiamSats_AN);
            MainForm.configs.LoadDiemGiamSat_GiaoThong(ref diemGiamSats_GT);

            cbxViTriCam.Visible = true;
            cbxViTriCam.SelectedIndex = 0;
            hienViTri(0);

            timer1.Start();

            LoadCanhBaoKhuonMat();
            DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);
            Int64 countBS_CanhBao = 0;
            LoadCanhBaoBienSo(dateFrom_, ref countBS_CanhBao);
        }
        public void LoadCanhBaoKhuonMat()
        {
            //try
            //{
            //    string tenBang = "tblEvent_" + DateTime.Now.ToString("yyyy_MM");
            //    DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);


            //    //string command = "select top(20) * from " + tenBang + " where EventDateTime >= '" + dateFrom_.AddDays(-1) + "' and IsDoiChieuThanhCong = '1' order by id desc";
            //    string command = "select top(20) * from " + tenBang + " where EventDateTime >= '" + dateFrom_ + "' and IsDoiChieuThanhCong = '1' order by id desc";


            //    DataTable dt = MainForm.configs.databaseConnection.GetTable(command);
            //    if (dt != null && dt.Rows.Count > 0)
            //    {
            //        for (int i = 0; i < dt.Rows.Count; i++)
            //        {
            //            DataRow dtr = dt.Rows[i];
            //            panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();
            //            faceInfo.ipMayXuLy = dtr["IPMayXuLy"].ToString();

            //            //faceInfo.Tag = i;
            //            faceInfo.TenCam = dtr["TenCam"].ToString();
            //            faceInfo.IDEvent = Convert.ToInt64(dtr["ID"].ToString());
            //            faceInfo.FaceDateTime = Convert.ToDateTime(dtr["EventDateTime"].ToString());
            //            faceInfo.FaceImageFile = dtr["FileAnh"].ToString() + "KM.jpg";
            //            faceInfo.FileAnhTrungKhop = dtr["FileAnhTrungKhop"].ToString();

            //            faceInfo.fileAnh = dtr["FileAnh"].ToString();
            //            faceInfo.fileAnhGoc = dtr["FileAnhGoc"].ToString();

            //            faceInfo.isDoiChieuOK = true;
            //            faceInfo.ThongTin = dtr["TenCam"].ToString() + " - " + dtr["TenNhanVien"].ToString() + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
            //            faceInfo.setColor(Color.Red);
            //            faceInfo.MaDuyNhat = dtr["MaUID"].ToString();
            //            flpKMCanhBao.Controls.Add(faceInfo);
            //            //flpDSNguoiLa.AutoScrollPosition = new Point(
            //            //            flpDSNguoiLa.AutoScrollPosition.X,
            //            //            faceXuLy.Location.Y - flpDSNguoiLa.AutoScrollPosition.Y);
            //            flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));

            //            //if (flpKMCanhBao.Controls.Count >= 20)
            //            //{
            //            //    flpKMCanhBao.Controls.RemoveAt(flpKMCanhBao.Controls.Count - 1);
            //            //}
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{

            //    Configuration.logger.Error(ex.ToString());
            //}
        }

        public void LoadCanhBaoBienSo(DateTime dateFrom_, ref Int64 countBS_CanhBao)
        {
            try
            {
                //DateTime dateFrom_ = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, 0, 0, 0);


                string tenBang = "tbleventbs_" + dateFrom_.ToString("yyyy_MM_dd");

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

                    foreach (IHit<BienSoLuuES> item in response.Hits)
                    {
                        panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();
                        flpBSCanhBao.Controls.Add(faceInfo);
                        ////faceInfo.Tag = i;                   
                        //faceInfo.ipMayXuLy = item.Source.IPMay;
                        //faceInfo.TenCam = item.Source.ViTri;
                        //faceInfo.FaceDateTime = item.Source.EventDateTime;
                        //faceInfo.FaceImageFile = item.Source.PathImageBienSo;

                        //faceInfo.fileAnh = item.Source.PathImageToanCanhVeHinh;
                        //faceInfo.fileAnhGoc = item.Source.PathImageToanCanh;
                        //faceInfo.tblTenBang = tenBang;

                        //faceInfo.ThongTin = item.Source.PlateNumber + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");

                        ////faceInfo.IDEvent = kmtd.idEvent;
                        //faceInfo.loaiBaoCao = 1;
                        ////faceInfo.tblTenBang = mqtt_WebBaoCao_BS..tenBang;
                        //faceInfo.idElasticBienSo = item.Source.PlateNumber;
                        //faceInfo.isDoiChieuOK = true;
                        //faceInfo.setColor(Color.Red);
                        flpBSCanhBao.Controls.Add(faceInfo);

                        flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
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
        private void AddMarker(PointLatLng pointToAdd, string idCam, string tenCam, Bitmap bmpMarker, string loaiCam)
        {
            //Bitmap bmpMarker = (Bitmap)Image.FromFile("img/location.png");  
            var marker = new GMarkerGoogle(pointToAdd, bmpMarker)
            {
                //ToolTipText = $"{tenCam}, \nVĩ độ: {pointToAdd.Lat}, \nKinh độ: {pointToAdd.Lng}, \nIP: {ipCam}"
                ToolTipText = $"{tenCam}, \n{loaiCam}, ID: {idCam}"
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

                            AddMarker(point, diemGiamSats_AN[i].MaSoDiemGS.ToString(), diemGiamSats_AN[i].MoTaDiemGS, bmp, "Cam an ninh");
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

                            AddMarker(point, diemGiamSats_GT[i].MaSoDiemGS.ToString(), diemGiamSats_GT[i].MoTaDiemGS, bmp, "Cam giao thông");
                        }
                    }
                }
                map.Overlays.Add(markers);
                map.ZoomAndCenterMarkers("markers");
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
                        if (idcamstring == diemGiamSats_AN[i].MaSoDiemGS.ToString())
                        {
                            ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                            tenCam = diemGiamSats_AN[i].MoTaDiemGS;
                            break;
                        }
                    }
                    //MessageBox.Show("cam an ninh");
                    frmViewCamera frm = new frmViewCamera();                    
                    ObjectCamera ob = new ObjectCamera();               
                    ob.tenCam = "Cam an ninh " + tenCam;
                    ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frm.objectCamera = ob;
                    frm.ShowDialog();
                }
                else
                {
                    //MessageBox.Show("cam giao thong");
                    string ipMayVMS = "";
                    string tenCam = "";
                    for (int i = 0; i < diemGiamSats_GT.Count; i++)
                    {
                        if (idcamstring == diemGiamSats_GT[i].MaSoDiemGS.ToString())
                        {
                            ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                            tenCam = diemGiamSats_GT[i].MoTaDiemGS;
                            break;
                        }
                    }
                    //MessageBox.Show("cam an ninh");
                    frmViewCamera frm = new frmViewCamera();
                    ObjectCamera ob = new ObjectCamera();
                    ob.tenCam = "Cam an ninh " + tenCam;
                    ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                    frm.objectCamera = ob;
                    frm.ShowDialog();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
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
                                    if (idcamstring == diemGiamSats_AN[i].MaSoDiemGS.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_AN[i].IPMayVMS;
                                        tenCam = diemGiamSats_AN[i].MoTaDiemGS;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
                                listObjectCameras.Add(ob);
                            }
                            else
                            {
                                //MessageBox.Show("cam giao thong");
                                string ipMayVMS = "";
                                string tenCam = "";
                                for (int i = 0; i < diemGiamSats_GT.Count; i++)
                                {
                                    if (idcamstring == diemGiamSats_GT[i].MaSoDiemGS.ToString())
                                    {
                                        ipMayVMS = diemGiamSats_GT[i].IPMayVMS;
                                        tenCam = diemGiamSats_GT[i].MoTaDiemGS;
                                        break;
                                    }
                                }

                                ObjectCamera ob = new ObjectCamera();
                                ob.tenCam = "Cam an ninh " + tenCam;
                                ob.linkRTSP = "rtsp://" + ipMayVMS + ":8554/view100/cam" + idcamstring;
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
                        frmViewCamera frm = new frmViewCamera();
                        frm.objectCamera = listObjectCameras[0];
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
        }

        private void btnHienBanDo_Click(object sender, EventArgs e)
        {
            hienViTri(cbxViTriCam.SelectedIndex);
        }



        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(chkIsChonNhieuCam.Checked)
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
                //bienso
                styleAnNinh.Width = 26;
                if (cbxLoaiHienThi.SelectedIndex == 0)
                {
                    //km + an
                    styleKhuonMat.Width = 33;
                    styleBienSo.Width = 33;
                    styleAnNinh.Width = 34;

                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 1)
                {
                    //km + bs
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 0;

                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 2)
                {
                    //km + an
                    styleKhuonMat.Width = 50;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 50;
                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 3)
                {
                    //bs + an
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 50;
                    styleAnNinh.Width = 50;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 4)
                {
                    styleKhuonMat.Width = 100;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 0;
                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 5)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 100;
                    styleAnNinh.Width = 0;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = false;
                }
                else if (cbxLoaiHienThi.SelectedIndex == 6)
                {
                    styleKhuonMat.Width = 0;
                    styleBienSo.Width = 0;
                    styleAnNinh.Width = 100;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = true;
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
                    MainForm.configs.isDangChayBaoCaoCapNhatBanDoSo = true;
                    MainForm.configs.isKhuonMatBCCapNhat = true;
                    MainForm.configs.isBienSoBCCapNhat = true;
                    MainForm.configs.isAnNinhBCCapNhat = true;
                    cbxLoaiHienThi.SelectedIndex = 0;
                }
                else
                {
                    styleBanDoSo.Height = 100;
                    styleCanhBao.Height = 0;
                    MainForm.configs.isDangChayBaoCaoCapNhatBanDoSo = false;
                    MainForm.configs.isKhuonMatBCCapNhat = false;
                    MainForm.configs.isBienSoBCCapNhat = false;
                    MainForm.configs.isAnNinhBCCapNhat = false;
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
            if (!HienThiBSWorker.IsBusy)
                HienThiBSWorker.RunWorkerAsync();
            if (!HienThiKMWorker.IsBusy)
                HienThiKMWorker.RunWorkerAsync();
            if (!HienThiANWorker.IsBusy)
                HienThiANWorker.RunWorkerAsync();
        }

        private void HienThiKMWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (MainForm.configs.listKhuonMatsBCCapNhat.Count > 0)
                    {
                        try
                        {
                            string data = (string)MainForm.configs.listKhuonMatsBCCapNhat.Dequeue();

                            MQTT_WebBaoCao_KM mqtt_WebBaoCao_KM = JsonConvert.DeserializeObject<MQTT_WebBaoCao_KM>(data);
                            if (mqtt_WebBaoCao_KM.isThemMoi)
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK)
                                {
                                    panelKhuonMat2Anh faceInfo = new panelKhuonMat2Anh();
                                    //faceInfo.Tag = i;
                                    //faceInfo.TenCam = mqtt_WebBaoCao_KM.viTri;
                                    //faceInfo.IDEvent = mqtt_WebBaoCao_KM.IDEvent;
                                    //faceInfo.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                    //faceInfo.FaceImageFile = mqtt_WebBaoCao_KM.fileAnhKM;
                                    //faceInfo.FileAnhTrungKhop = mqtt_WebBaoCao_KM.fileAnhTrungKhop;

                                    //faceInfo.fileAnh = mqtt_WebBaoCao_KM.fileAnh;
                                    //faceInfo.fileAnhGoc = mqtt_WebBaoCao_KM.fileAnh;

                                    //faceInfo.isDoiChieuOK = mqtt_WebBaoCao_KM.isDoiChieuOK;
                                    //faceInfo.ThongTin = mqtt_WebBaoCao_KM.viTri + " - " + mqtt_WebBaoCao_KM.tenNhanVien + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
                                    //faceInfo.setColor(Color.Red);
                                    //faceInfo.MaDuyNhat = mqtt_WebBaoCao_KM.faceControl_MaDuyNhat;
                                    flpKMCanhBao.Controls.Add(faceInfo);
                                    //flpDSNguoiLa.AutoScrollPosition = new Point(
                                    //            flpDSNguoiLa.AutoScrollPosition.X,
                                    //            faceXuLy.Location.Y - flpDSNguoiLa.AutoScrollPosition.Y);
                                    flpKMCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));

                                    if (flpKMCanhBao.Controls.Count >= 20)
                                    {
                                        flpKMCanhBao.Controls.RemoveAt(flpKMCanhBao.Controls.Count - 1);
                                    }

                                    if (MainForm.configs.thoiGianHienCanhBaoPopup > 0)
                                    {
                                        ThongTinKhuonMatGiong frm = new ThongTinKhuonMatGiong();
                                        frm.ObjectKM.IdEvent = mqtt_WebBaoCao_KM.IDEvent;
                                        frm.ObjectKM.EventDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                        frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;
                                        frm.ShowDialog();
                                    }
                                }                             
                            }
                            else
                            {
                                if (mqtt_WebBaoCao_KM.isDoiChieuOK && flpKMCanhBao.Controls.Count > 0)
                                {
                                    foreach (Control controlKM in flpKMCanhBao.Controls)
                                    {
                                        //cap nhat vao control da co
                                        panelKhuonMat2Anh faceKMControl = (panelKhuonMat2Anh)controlKM;
                                        //if (faceKMControl.MaDuyNhat == mqtt_WebBaoCao_KM.faceControl_MaDuyNhat)
                                        //{

                                        //    faceKMControl.IDEvent = mqtt_WebBaoCao_KM.IDEvent;
                                        //    faceKMControl.fileAnh = mqtt_WebBaoCao_KM.fileAnh;
                                        //    faceKMControl.FileAnhTrungKhop = mqtt_WebBaoCao_KM.fileAnhTrungKhop + "KM.jpg";

                                        //    faceKMControl.ThongTin = mqtt_WebBaoCao_KM.viTri + " - " + mqtt_WebBaoCao_KM.tenNhanVien + " - " + mqtt_WebBaoCao_KM.thoiGian;
                                        //    faceKMControl.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_KM.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                                        //    //faceKMControl.idDoiTuong = ketQuaKhuonMat.IDDoiTuong;
                                        //    break;
                                        //}
                                    }
                                }
                           

                            }
                        }
                        catch (Exception ex)
                        {
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                });
            }
        }

        private void HienThiBSWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (MainForm.configs.listBienSosBCCapNhat.Count > 0)
                    {
                        try
                        {
                            string data = (string)MainForm.configs.listBienSosBCCapNhat.Dequeue();

                            KetQuaKhuonMat mqtt_WebBaoCao_BS = JsonConvert.DeserializeObject<KetQuaKhuonMat>(data);

                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();

                          //  //faceInfo.Tag = i;
                          //  faceInfo.TenCam = mqtt_WebBaoCao_BS.TenCam;
                          //  faceInfo.FaceDateTime = mqtt_WebBaoCao_BS.FaceDateTime;
                          ////  faceInfo.FaceImageFile = mqtt_WebBaoCao_BS.fileAnh;

                          // // faceInfo.fileAnh = mqtt_WebBaoCao_BS.fileAnh;
                          // // faceInfo.fileAnhGoc = mqtt_WebBaoCao_BS.fileAnh;
                          //  //faceInfo.tblTenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");

                          //  faceInfo.ThongTin = mqtt_WebBaoCao_BS.BienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("dd/MM/yyyy HH:mm:ss");

                          //  //faceInfo.IDEvent = kmtd.idEvent;
                          //  //faceInfo.loaiBaoCao = 1;
                          //  //faceInfo.tblTenBang = mqtt_WebBaoCao_BS..tenBang;
                          // // faceInfo.idElasticBienSo = mqtt_WebBaoCao_BS.BienSo;
                          //  faceInfo.isDoiChieuOK = mqtt_WebBaoCao_BS.isDoiChieuOK;
                          //  if (faceInfo.isDoiChieuOK)
                          //  {
                          //   //   faceInfo.setColor(Color.Red);
                          //      flpBSCanhBao.Controls.Add(faceInfo);
                          //      flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
                          //      if (flpBSCanhBao.Controls.Count >= 20)
                          //      {
                          //          flpBSCanhBao.Controls.RemoveAt(flpBSCanhBao.Controls.Count - 1);
                          //      }

                          //      if (MainForm.configs.thoiGianHienCanhBaoPopup > 0)
                          //      {
                          //          ThongTinBienSo2 frm = new ThongTinBienSo2();
                          //          frm.thongtin = mqtt_WebBaoCao_BS.BienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
                          //          frm.loaiBaoCao = "bs";
                          //          frm.tenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");
                          //          frm.idElasticBienSo = mqtt_WebBaoCao_BS.BienSo;
                          //          frm.bienso = mqtt_WebBaoCao_BS.BienSo;
                          //          frm.vehicleImagePath = mqtt_WebBaoCao_BS.fileAnh;
                          //          frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;
                          //          frm.ShowDialog();
                          //      }
                          //  }
                  
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                });
            }
        }

        private void HienThiBSWorker_DoWork_old(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    while (MainForm.configs.listBienSosBCCapNhat.Count > 0)
                    {
                        try
                        {
                            string data = (string)MainForm.configs.listBienSosBCCapNhat.Dequeue();

                            MQTT_WebBaoCao_BS mqtt_WebBaoCao_BS = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(data);

                            panelKhuonMat1Anh faceInfo = new panelKhuonMat1Anh();

                            ////faceInfo.Tag = i;
                            //faceInfo.TenCam = mqtt_WebBaoCao_BS.viTri;
                            //faceInfo.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_BS.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                            ////faceInfo.FaceImageFile = mqtt_WebBaoCao_BS.fileAnhBS;

                            ////faceInfo.fileAnh = mqtt_WebBaoCao_BS.fileAnhBS;
                            ////faceInfo.fileAnhGoc = mqtt_WebBaoCao_BS.fileAnh;
                            ////faceInfo.tblTenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");

                            //faceInfo.ThongTin = mqtt_WebBaoCao_BS.bienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");

                            ////faceInfo.IDEvent = kmtd.idEvent;
                            ////faceInfo.loaiBaoCao = 1;
                            ////faceInfo.tblTenBang = mqtt_WebBaoCao_BS..tenBang;
                            ////faceInfo.idElasticBienSo = mqtt_WebBaoCao_BS.bienSo;
                            //faceInfo.isDoiChieuOK = mqtt_WebBaoCao_BS.isDoiChieuOK;
                            //if (faceInfo.isDoiChieuOK)
                            //{
                            //   // faceInfo.setColor(Color.Red);
                            //    flpBSCanhBao.Controls.Add(faceInfo);
                            //    flpBSCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
                            //    if (flpBSCanhBao.Controls.Count >= 20)
                            //    {
                            //        flpBSCanhBao.Controls.RemoveAt(flpBSCanhBao.Controls.Count - 1);
                            //    }

                            //    if (MainForm.configs.thoiGianHienCanhBaoPopup > 0)
                            //    {
                            //        ThongTinBienSo2 frm = new ThongTinBienSo2();
                            //        frm.thongtin = mqtt_WebBaoCao_BS.bienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
                            //        frm.loaiBaoCao = "bs";
                            //        frm.tenBang = "tbleventbs_" + faceInfo.FaceDateTime.ToString("yyyy_MM_dd");
                            //        frm.idElasticBienSo = mqtt_WebBaoCao_BS.bienSo;
                            //        frm.bienso = mqtt_WebBaoCao_BS.bienSo;
                            //        frm.vehicleImagePath = mqtt_WebBaoCao_BS.fileAnhBS;
                            //        frm.CountDemNguoc = MainForm.configs.thoiGianHienCanhBaoPopup;
                            //        frm.ShowDialog();
                            //    }
                            //}

                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show(ex.ToString());
                            Configuration.logger.Error(ex.ToString());
                        }
                    }
                });
            }
        }

        private void HienThiANWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (!worker.CancellationPending)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    //while (MainForm.configs.listAnNinhsBCCapNhat.Count > 0)
                    //{
                    //    try
                    //    {
                    //        string data = (string)MainForm.configs.listAnNinhsBCCapNhat.Dequeue();
                    //        MQTT_WebBaoCao_BS mqtt_WebBaoCao_AN = JsonConvert.DeserializeObject<MQTT_WebBaoCao_BS>(data);

                    //        FaceInfoPanel_AnNinh faceInfo = new FaceInfoPanel_AnNinh();
                    //        //faceInfo.Tag = i;
                    //        faceInfo.TenCam = mqtt_WebBaoCao_AN.viTri;
                    //        faceInfo.FaceDateTime = DateTime.ParseExact(mqtt_WebBaoCao_AN.thoiGian, "dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);
                    //        faceInfo.FaceImageFile = mqtt_WebBaoCao_AN.fileAnhAN;
                    //        faceInfo.fileAnh = mqtt_WebBaoCao_AN.fileAnh;
                    //        faceInfo.fileAnhGoc = mqtt_WebBaoCao_AN.fileAnh;

                    //        faceInfo.ThongTin = mqtt_WebBaoCao_AN.bienSo + " - " + faceInfo.TenCam + " - " + faceInfo.FaceDateTime.ToString("HH:mm:ss");
                    //        if (mqtt_WebBaoCao_AN.loiViPham == "DanhNhau")
                    //        {
                    //            faceInfo.TieuDe = "Đánh nhau";
                    //            faceInfo.loaiBaoCao = 2;
                    //            faceInfo.tblTenBang = "tblEventDanhNhau_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "VungCam")
                    //        {
                    //            faceInfo.TieuDe = "Vùng cấm";
                    //            faceInfo.loaiBaoCao = 3;
                    //            faceInfo.tblTenBang = "tblEventVungCam_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "DamDong")
                    //        {
                    //            faceInfo.TieuDe = "Đám đông";
                    //            faceInfo.loaiBaoCao = 4;
                    //            faceInfo.tblTenBang = "tblEventDamDong_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "VuKhi")
                    //        {
                    //            faceInfo.TieuDe = "Vũ khí";
                    //            faceInfo.loaiBaoCao = 5;
                    //            faceInfo.tblTenBang = "tblEventVuKhi_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "Nga")
                    //        {
                    //            faceInfo.TieuDe = "Cảnh báo Ngã";
                    //            faceInfo.loaiBaoCao = 6;
                    //            faceInfo.tblTenBang = "tblEventNga_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "KhoiChay")
                    //        {
                    //            faceInfo.TieuDe = "Khói cháy";
                    //            faceInfo.loaiBaoCao = 7;
                    //            faceInfo.tblTenBang = "tblEventKhoiChay_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "CamChe")
                    //        {
                    //            faceInfo.TieuDe = "Cam che";
                    //            faceInfo.loaiBaoCao = 8;
                    //            faceInfo.tblTenBang = "tblEventCamChe_" + faceInfo.FaceDateTime.ToString("yyyy_MM");
                    //        }
                    //        else if (mqtt_WebBaoCao_AN.loiViPham == "TaiNan")
                    //        {
                    //            faceInfo.TieuDe = "Tai nạn";
                    //            faceInfo.loaiBaoCao = 9;
                    //            faceInfo.tblTenBang = "tblEventTN_" + faceInfo.FaceDateTime.ToString("yyyy_M");
                    //        }

                    //        faceInfo.IDEvent = mqtt_WebBaoCao_AN.IDEvent;
                    //        flpANCanhBao.Controls.Add(faceInfo);
                    //        flpANCanhBao.SafeInvoke(d => d.Controls.SetChildIndex(faceInfo, 0));
                    //        if (flpANCanhBao.Controls.Count >= MainForm.configs.soKhuonMatPhanTrang)
                    //        {
                    //            flpANCanhBao.Controls.RemoveAt(flpANCanhBao.Controls.Count - 1);
                    //        }
                    //    }
                    //    catch (Exception ex)
                    //    {
                    //        Configuration.logger.Error(ex.ToString());
                    //    }
                    //}
                });
            }
        }
    }
}
